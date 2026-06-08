using System.Web.Services.Protocols;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

internal class ViewsAddModPageCallBack : PJServerCallBack
{
	protected override void ProcessRequest()
	{
		try
		{
			SetData("idOperation", GetInputAsString("idOperation"));
			string inputAsString = GetInputAsString("idOperation");
			string text;
			if ((text = inputAsString) != null && text == "CheckName")
			{
				CheckName();
			}
		}
		catch (SoapException)
		{
			base.Error = 16600;
		}
	}

	private void CheckName()
	{
		int inputAsInt = GetInputAsInt("idViewTypeToCheck");
		string viewName = GetInputAsString("idViewNameToCheck").Trim();
		base.PjContext.PSI.PWAWebService.ViewCheckDuplicateViewName(inputAsInt, viewName);
	}
}
