using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Http;
using Microsoft.JSInterop;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace FoodShare
{
    public partial class ComponentBaseEx : ComponentBase
    {
        [Inject]
        public NavigationManager NavigationManager { get; set; }

        [Inject]
        public IServiceProvider Service { get; set; }

        [Inject]
        private IHttpContextAccessor httpContext { get; set; }

        public HttpContext HttpContext => httpContext.HttpContext;

        private string url;

        public virtual double FPS { get; set; } = 0;

        public virtual bool IsPage { get; set; } = true;

        protected override void OnAfterRender(bool firstRender)
        {
            base.OnAfterRender(firstRender);
            if (firstRender)
            {
                url = NavigationManager.Uri;
                //NavigationManager.LocationChanged += HandleLocationChange;
                this.task = Task.Run(AutoUpdate);
            }
        }

        private Task task;
        static List<Task> tasks = new List<Task>();

        private async Task AutoUpdate()
        {
            try
            {
                lock (tasks)
                    tasks.Add(task);

                double fps_delay;
                if (FPS > 0) fps_delay = 1000 / FPS; else fps_delay = 0;
                for (; ; await Task.Delay(1))
                {
                    var cnt = tasks.Count;
                    if (this.IsPage)
                    {
                        var uri = NavigationManager.Uri;
                        if (uri != this.url)
                            break;
                    }
                    var http = HttpContext;
                    if (http == null)
                        break;
                    try
                    {
                        if (CheckUpdate(ref _version))
                            await UpdateAsync();
                    }
                    catch { }
                    try
                    {
                        await this.OnTick();
                    }
                    catch { }
                    if (fps_delay > 0)
                    {
                        await UpdateAsync();
                        await Task.Delay((int)fps_delay);
                    }
                }
            }
            finally
            {
                lock (tasks)
                    tasks.Remove(task);
                OnPageClose();
            }
        }

        protected virtual void OnPageClose() { }

        protected virtual Task OnTick() => Task.CompletedTask;

        public virtual void Update() { try { InvokeAsync(StateHasChanged); } catch { } }
        public virtual async Task UpdateAsync() { try { await InvokeAsync(StateHasChanged); } catch { } }

        private int _version;

        protected virtual bool CheckUpdate(ref int version) { return false; }
    }

    partial class ComponentBaseEx
    {
        [Inject]
        public IJSRuntime js { get; set; }

        [CascadingParameter]
        public LayoutComponentBase Layout { get; set; }

        //[CascadingParameter]
        //public Components.Layout.MainLayout MainLayout { get; set; }

        public static void Sql_Load(Radzen.LoadDataArgs e, StringBuilder sql1, string defaultField, bool limit = true, Radzen.SortOrder defaultField_order = Radzen.SortOrder.Descending)
        {
            int sort_cnt = 0;
            if (e.Sorts != null)
            {
                foreach (var s in e.Sorts)
                {
                    sql1.Append(sort_cnt == 0 ? " ORDER BY " : ", ")
                        .Append(s.Property)
                        .Append(s.SortOrder == Radzen.SortOrder.Ascending ? " ASC" : " DESC");
                    sort_cnt++;
                }
            }
            if (sort_cnt == 0 && !string.IsNullOrEmpty(defaultField))
            {
                sql1.Append(" ORDER BY ");
                sql1.Append(defaultField);
                sql1.Append(defaultField_order == Radzen.SortOrder.Ascending ? " ASC " : " DESC ");
            }

            if (limit)
                sql1.Append($" OFFSET {e.Skip ?? 0} ROWS FETCH NEXT {e.Top} ROWS ONLY;");
        }

        public static void Sqlite_Load(Radzen.LoadDataArgs e, StringBuilder sql1, string defaultField, bool limit = true, Radzen.SortOrder defaultField_order = Radzen.SortOrder.Descending)
        {
            int sort_cnt = 0;
            if (e.Sorts != null)
            {
                foreach (var s in e.Sorts)
                {
                    sql1.Append(sort_cnt == 0 ? " ORDER BY " : ", ")
                        .Append(s.Property)
                        .Append(s.SortOrder == Radzen.SortOrder.Ascending ? " ASC" : " DESC");
                    sort_cnt++;
                }
            }
            if (sort_cnt == 0 && !string.IsNullOrEmpty(defaultField))
            {
                sql1.Append(" ORDER BY ");
                sql1.Append(defaultField);
                sql1.Append(defaultField_order == Radzen.SortOrder.Ascending ? " ASC " : " DESC ");
            }

            if (limit)
                sql1.Append($" LIMIT {e.Top} OFFSET {e.Skip ?? 0};");
        }

        public string FormatTime(DateTime? t, string format = WebApplicationInit.TimeFormat2) => t?.ToString(format ?? WebApplicationInit.TimeFormat2);

        private TimeCounter Watchdog_Timer = new TimeCounter(false);
        protected async Task ClearWatchdog()
        {
            if (Watchdog_Timer.IsTimeout(5000, true))
            {
                try { await js.InvokeVoidAsync("clearWatchdog"); }
                catch { }
            }
        }
    }

    public abstract class ComponentBaseEx<T> : ComponentBaseEx
    {
        public override double FPS { get; set; } = 2;
        protected Radzen.Blazor.RadzenDataGrid<T> dataGrid;
        protected virtual int rowsCount { get; set; }
        protected virtual int pageSize { get; set; } = 50;
        protected virtual IEnumerable<int> pageSizeOptions { get; set; } = new int[] { 10, 25, 50, 100, 250, 500 };
        protected virtual void msg_err(Exception ex) { }

        protected bool isRefreshData;
        public Task RefreshDataAsync() => RefreshDataAsync(true);
        public Task RefreshDataAsync(bool reload)
        {
            isRefreshData = !reload;
            return dataGrid.RefreshDataAsync();
        }

        protected bool isLoading;
        protected async Task LoadData(Radzen.LoadDataArgs e)
        {
            try
            {
                if (isRefreshData) return;
                isLoading = true;
                await UpdateAsync();
                await OnLoadData(e);
            }
            catch (Exception ex) { msg_err(ex); }
            finally { isLoading = isRefreshData = false; }
        }

        protected abstract Task OnLoadData(Radzen.LoadDataArgs e);
    }
}
