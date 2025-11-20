using Test21.Apps.Views;

namespace Test21.Apps;

[App(icon: Icons.ChartBar, path: ["Apps"])]
public class DashboardApp : ViewBase
{
    public override object? Build()
    {
        var range = this.UseState(() => (fromDate:DateTime.Today.Date.AddDays(-30), toDate:DateTime.Today.Date));
        
        var header = Layout.Horizontal().Align(Align.Right)
                    | range.ToDateRangeInput();
        
        var fromDate = range.Value.fromDate;
        var toDate = range.Value.toDate;
        
        var metrics =
                Layout.Grid().Columns(4)
| new TotalRevenueMetricView(fromDate, toDate).Key(fromDate, toDate)| new NumberOfClosedDealsMetricView(fromDate, toDate).Key(fromDate, toDate)| new AverageDealValueMetricView(fromDate, toDate).Key(fromDate, toDate)| new NumberOfNewCustomersMetricView(fromDate, toDate).Key(fromDate, toDate)| new NumberOfActivitiesLoggedMetricView(fromDate, toDate).Key(fromDate, toDate)| new TopPerformingAgentMetricView(fromDate, toDate).Key(fromDate, toDate)| new CustomerRetentionRateMetricView(fromDate, toDate).Key(fromDate, toDate)| new AverageTimeToCloseADealMetricView(fromDate, toDate).Key(fromDate, toDate)            ;

        var charts =
                Layout.Grid().Columns(3)
| new DailyDealsClosedLineChartView(fromDate, toDate).Key(fromDate, toDate)| new AgentActivityDistributionPieChartView(fromDate, toDate).Key(fromDate, toDate)| new DailyRevenueGeneratedLineChartView(fromDate, toDate).Key(fromDate, toDate)| new CommunicationSourceUsagePieChartView(fromDate, toDate).Key(fromDate, toDate)| new DailyNewCustomersLineChartView(fromDate, toDate).Key(fromDate, toDate)| new ActivityTypesOverTimeLineChartView(fromDate, toDate).Key(fromDate, toDate)            ;

        return Layout.Horizontal().Align(Align.Center) | 
               new HeaderLayout(header, Layout.Vertical() 
                            | metrics
                            | charts
                ).Width(Size.Full().Max(300));
    }
}