using Radzen;
using Radzen.Blazor;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;

namespace FoodShare
{
    public partial class AppSettings
    {
        private RadzenDataGrid<ConfigRow> dataGrid;
        private List<ConfigRow> rowsData;
        private int rowsCount;
        private int[] pageSizeOptions = new int[] { 50, 100, 250, 500 };
        private int pageSize = 100;

        private List<BlazorBootstrap.ToastMessage> messages = new List<BlazorBootstrap.ToastMessage>();
        private void msg_err(Exception ex) => messages.Add(new BlazorBootstrap.ToastMessage { Type = BlazorBootstrap.ToastType.Danger, Title = ex.Message, Message = ex.Message });
        private void OnRowSelect(ConfigRow row) { }

        private bool isLoading;
        private bool isRefreshData;
        private async Task RefreshDataAsync(bool reload = true)
        {
            isRefreshData = !reload;
            await dataGrid.RefreshDataAsync();
        }

        private void OnLoadData(LoadDataArgs e)
        {
            try
            {
                if (isRefreshData) return;
                isLoading = true;
                foreach (var db in ConfigDb.Instance.OpenDb())
                {
                    var sql1 = new StringBuilder($@"SELECT * FROM {TableName<ConfigRow>.Value}");
                    var sql2 = new StringBuilder($"SELECT COUNT(*) FROM {TableName<ConfigRow>.Value}");

                    ComponentBaseEx.Sql_Load(e, sql1, "Id");

                    var query = db.Query<ConfigRow>(sql1.ToString());

                    rowsData = query.ToList();
                    rowsCount = db.ExecuteScalar<int>(sql2.ToString());
                    rows_bak.Clear();
                    delete_button.Clear();
                }
            }
            catch (Exception ex) { msg_err(ex); }
            finally { isLoading = isRefreshData = false; }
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
                var row_new = ConfigDb.Instance.UpdateRow(row, row_old);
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
                    ConfigDb.Instance.DeleteRow(row);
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
