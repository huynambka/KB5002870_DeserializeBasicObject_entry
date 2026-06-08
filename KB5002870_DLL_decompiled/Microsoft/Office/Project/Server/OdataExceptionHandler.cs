using System;
using System.Data.Services;
using System.Globalization;
using System.IO;
using System.ServiceModel.Channels;
using Microsoft.Office.Project.PWA;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Exceptions;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Odata;

namespace Microsoft.Office.Project.Server;

internal sealed class OdataExceptionHandler : DataService<object>
{
	private Exception ex;

	private string localizedMessage;

	private string localeName;

	private int statusCode;

	private PSErrorID errorCode;

	public static void InitializeService(DataServiceConfiguration config)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		config.DataServiceBehavior.MaxProtocolVersion = OdataService.MAX_PROTOCOL_VERSION;
		try
		{
			config.UseVerboseErrors = PsiService.Local.OdataServiceConfiguration.UseVerboseErrors;
		}
		catch (Exception ex)
		{
			config.UseVerboseErrors = false;
			ULS.SendExceptionTag(278983u, ULSCat.msoulscat_PS_OData, ex, string.Format(CultureInfo.InvariantCulture, "Exception encountered when determining if the service should display verbose erros. The exception is ignored, and the service will {0}display verbose errors", new object[1] { config.UseVerboseErrors ? "" : "not " }));
		}
	}

	private OdataExceptionHandler(int statusCode, PSErrorID errorCode, string localeName, string localizedMessage, Exception ex)
	{
		this.ex = ex;
		this.localeName = localeName;
		this.localizedMessage = localizedMessage;
		this.statusCode = statusCode;
		this.errorCode = errorCode;
	}

	protected override void OnStartProcessingRequest(ProcessRequestArgs args)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		string text;
		if (errorCode != PSErrorID.NoError)
		{
			int num = (int)errorCode;
			text = num.ToString();
		}
		else
		{
			text = string.Empty;
		}
		string text2 = text;
		throw new DataServiceException(statusCode, text2, localizedMessage, localeName, ex);
	}

	public static Message BuildFaultMessage(string errorMessageResourceId, CultureInfo culture, Exception ex)
	{
		PSErrorID pSErrorID = PSErrorID.NoError;
		bool isAuthenticationException = false;
		string text;
		if (ex is UnauthorizedAccessException)
		{
			text = PJUtility.GetLocalizedString("SHARED_ERRMSG_ACCESSDENIED", culture);
			pSErrorID = PSErrorID.GeneralSecurityAccessDenied;
			isAuthenticationException = true;
		}
		else if (ex is UserUnlicensedException)
		{
			text = PJUtility.GetMissingLicenseTitle(culture);
			pSErrorID = PSErrorID.GeneralNotLicensed;
			isAuthenticationException = true;
		}
		else
		{
			text = PJUtility.GetLocalizedString(errorMessageResourceId, culture);
		}
		using Stream stream = new MemoryStream();
		return ((DataService<object>)new OdataExceptionHandler(GetStatusCode(isAuthenticationException), pSErrorID, culture.Name, text, FilterExceptionsThatShouldNotBeSurfaced(isAuthenticationException, ex))).ProcessRequestForMessage(stream);
	}

	private static int GetStatusCode(bool isAuthenticationException)
	{
		if (!isAuthenticationException)
		{
			return 500;
		}
		return 403;
	}

	private static Exception FilterExceptionsThatShouldNotBeSurfaced(bool isAuthenticationException, Exception exception)
	{
		if (!isAuthenticationException)
		{
			return exception;
		}
		return null;
	}
}
