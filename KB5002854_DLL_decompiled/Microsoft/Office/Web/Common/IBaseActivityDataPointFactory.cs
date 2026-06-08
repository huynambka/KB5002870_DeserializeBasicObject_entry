namespace Microsoft.Office.Web.Common;

public interface IBaseActivityDataPointFactory<T> where T : IBaseActivityDataPoint
{
	T Create(LogCategory logCategory);
}
