using Dapper;
using Microsoft.Extensions.DependencyInjection;
using Radzen;
using Radzen.Blazor;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodShare
{
    public partial class AppSettingsEdit
    {
        public override bool IsPage { get; set; } = false;

        private List<ConfigRow> rowsData;
        protected override IEnumerable<int> pageSizeOptions { get; set; } = new int[] { 50, 100, 250, 500 };

        private List<BlazorBootstrap.ToastMessage> messages = new List<BlazorBootstrap.ToastMessage>();
        protected override void msg_err(Exception ex) => messages.Add(new BlazorBootstrap.ToastMessage { Type = BlazorBootstrap.ToastType.Danger, Title = ex.Message, Message = ex.Message });
        private void OnRowSelect(ConfigRow row) { }

        private bool useSqlite = false;
        private bool UseSqlite
        {
            get => useSqlite;
            set
            {
                if (useSqlite != value)
                {
                    useSqlite = value;
                    Task.Run(() => RefreshDataAsync());
                }
            }
        }

        protected override async Task OnLoadData(LoadDataArgs e)
        {
            var sql1 = new StringBuilder($@"SELECT * FROM {TableName<ConfigRow>.Value}");
            var sql2 = new StringBuilder($"SELECT COUNT(*) FROM {TableName<ConfigRow>.Value}");
            try
            {
                if (useSqlite)
                {
                    lock (ConfigDb.Instance.Sync)
                    {
                        using (var db = ConfigDb.Instance.OpenDb())
                        {
                            ComponentBaseEx.Sqlite_Load(e, sql1, "Id", defaultField_order: SortOrder.Ascending);

                            var query = db.Query<ConfigRow>(sql1.ToString());

                            rowsData = query.ToList();
                            rowsCount = db.ExecuteScalar<int>(sql2.ToString());
                        }
                    }
                }
                else
                {
                    var dataService = Service.GetService<DataService>();
                    using (var db = await dataService.OpenCoreDbAsync())
                    {
                        ComponentBaseEx.Sql_Load(e, sql1, "Id", defaultField_order: SortOrder.Ascending);

                        var query = await db.QueryAsync<ConfigRow>(sql1.ToString());

                        rowsData = query.ToList();
                        rowsCount = await db.ExecuteScalarAsync<int>(sql2.ToString());
                    }
                }
            }
            finally
            {
                rows_bak.Clear();
                delete_button.Clear();
            }
        }

        private async Task AddRow()
        {
            var row = new ConfigRow { Key1 = "", Key2 = "" };
            rowsData.Insert(0, row);
            await RefreshDataAsync(false);
            await dataGrid.EditRow(row);
        }

        private Task CancelEditRow(ConfigRow row)
        {
            dataGrid.CancelEditRow(row);
            if (rows_bak.TryGetValue(row, out var row2))
            {
                rows_bak.Remove(row);
                rowsData.Replace(row, row2);
            }
            else
            {
                rowsData.Remove(row);
            }
            return RefreshDataAsync(false);
        }

        private Dictionary<ConfigRow, ConfigRow> rows_bak = new Dictionary<ConfigRow, ConfigRow>();
        private Task EditRow(ConfigRow row)
        {
            rows_bak[row] = row.Clone();
            return dataGrid.EditRow(row);
        }

        private async Task SaveRow(ConfigRow row)
        {
            rows_bak.TryGetValue(row, out var row_old);
            try
            {
                ConfigRow row_new;
                if (UseSqlite)
                    row_new = ConfigDb.Instance.UpdateRow(row, row_old);
                else
                    row_new = await Service.GetService<DataService>().UpdateRow(row, row_old);

                if (row_new != null)
                    rowsData.Replace(row, row_new);
                rows_bak.Remove(row);
                dataGrid.CancelEditRow(row);
                await RefreshDataAsync(false);
            }
            catch (Exception ex) { msg_err(ex); }
        }

        private Radzen.Blazor.Rendering.Popup delete_popup;
        private Dictionary<ConfigRow, RadzenButton> delete_button = new Dictionary<ConfigRow, RadzenButton>();
        private ConfigRow delete_row;
        private Task DeleteRow(ConfigRow row)
        {
            delete_row = row;
            var button = delete_button.GetValue(row);
            if (button == null)
                return Task.CompletedTask;
            return delete_popup.ToggleAsync(button.Element);
        }
        private async Task DeleteRow()
        {
            var row = delete_row;
            delete_row = null;
            await delete_popup.CloseAsync();
            try
            {
                if (row != null)
                {
                    if (UseSqlite)
                        ConfigDb.Instance.DeleteRow(row);
                    else
                        await Service.GetService<DataService>().DeleteRow(row);
                    rowsData.Remove(row);
                    await RefreshDataAsync(false);
                }
            }
            catch (Exception ex) { msg_err(ex); }
        }

        private void DeleteRow_Close()
        {
            delete_row = null;
        }
    }
}
