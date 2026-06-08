namespace Microsoft.Office.Web.Common;

public interface ITimeStamp : IReadOnlyTimeStamp
{
	void Stamp();

	void Reset();

	ITimeStamp Clone();
}
