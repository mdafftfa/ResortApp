namespace ResortApp.Web.ViewModels;

public class LineChartDto
{
    public List<ChartData> Series { get; set; } = [];
    public string[] Categories { get; set; } = [];
}

public class ChartData
{
    public string Name { get; set; } = string.Empty;
    public int[] Data { get; set; } = [];
}