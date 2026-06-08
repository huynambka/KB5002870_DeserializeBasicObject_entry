using System;
using System.Web.Services.Protocols;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.PWA;

internal abstract class PJManagePageCallBack : PJServerCallBack
{
	protected abstract string GuidsToActOn { get; }

	protected override void ProcessRequest()
	{
		base.Error = 0;
		base.Message = "Success";
		try
		{
			PerformPSIAction(CommaStringToGuidArray(GetInputAsString(GuidsToActOn)));
		}
		catch (SoapException e)
		{
			AppendErrorList(new PSClientError(e).GetAllErrors());
		}
		catch (Exception)
		{
			AppendErrorList("-1");
		}
	}

	protected static Guid[] CommaStringToGuidArray(string commaString)
	{
		Guid[] array = null;
		if (commaString != null)
		{
			string[] array2 = commaString.Split(',');
			array = new Guid[array2.Length];
			for (int i = 0; i < array2.Length; i++)
			{
				ref Guid reference = ref array[i];
				reference = new Guid(array2[i]);
			}
		}
		return array;
	}

	protected abstract void PerformPSIAction(Guid[] items);
}
