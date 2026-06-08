using System;
using System.Net.Sockets;
using Microsoft.AnalysisServices.AdomdClient;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class KPIAuthWork : IAuthenticatedWorkBI
{
	internal KPIAuthWork()
	{
	}

	public object Execute(object[] args)
	{
		//IL_004d: Expected O, but got Unknown
		//IL_008a: Expected O, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		if (args.Length < 1)
		{
			ULS.SendTraceTag(930115445u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "There is no parameter passed into the KPIAuthWork.Execute");
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)2412));
		}
		KPIConsts.ODCData oDCData = (KPIConsts.ODCData)args[0];
		AdomdConnection val = new AdomdConnection(oDCData.ConnectionString);
		try
		{
			val.Open();
			return val;
		}
		catch (AdomdConnectionException ex)
		{
			AdomdConnectionException ex2 = ex;
			val.Close();
			ULS.SendExceptionTag(946433381u, ULSCat.msoulscat_SPS_BusinessData, (Exception)(object)ex2, "Cannot connect to the server provided in the connection string: {0}.", oDCData.ConnectionString);
			throw new ArgumentException(((Exception)(object)ex2).Message, (Exception)(object)ex2);
		}
		catch (AdomdErrorResponseException ex3)
		{
			AdomdErrorResponseException ex4 = ex3;
			val.Close();
			ULS.SendExceptionTag(946433382u, ULSCat.msoulscat_SPS_BusinessData, (Exception)(object)ex4, "Cannot connect to the database provided in the connection string: {0}.", oDCData.ConnectionString);
			throw new ArgumentException(((Exception)(object)ex4).Message);
		}
		catch (SocketException ex5)
		{
			val.Close();
			ULS.SendExceptionTag(946433383u, ULSCat.msoulscat_SPS_BusinessData, ex5, "Cannot connect to the database provided in the connection string: {0}", oDCData.ConnectionString);
			throw new ArgumentException(ex5.Message);
		}
	}
}
