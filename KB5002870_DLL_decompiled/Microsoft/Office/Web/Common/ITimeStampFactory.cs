namespace Microsoft.Office.Web.Common;

public interface ITimeStampFactory
{
	ITimeStamp CreateTimeStamp();

	ITimeStamp CreateTimeStamp(bool stamp);
}
