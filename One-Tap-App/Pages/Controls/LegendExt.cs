using Syncfusion.Maui.Toolkit.Charts;

namespace One_Tap_App.Pages.Controls;

public class LegendExt : ChartLegend
{
	protected override double GetMaximumSizeCoefficient()
	{
		return 0.5;
	}
}
