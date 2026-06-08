namespace Microsoft.Office.Web.Common.Util;

public interface IPiiSearcherFactory
{
	IPiiSearcher GetPiiSeacher(PiiSearcherType type);
}
