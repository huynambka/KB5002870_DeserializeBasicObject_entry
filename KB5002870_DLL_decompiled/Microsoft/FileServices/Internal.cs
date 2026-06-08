using System;
using System.Collections.Specialized;
using System.Net;
using System.Text.RegularExpressions;
using System.Web;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "internal", RequiredRight = ResourceRight.None, ServerTypeId = "428161CA-B891-4D93-A578-5948B84FF92B", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal class Internal
{
	private static readonly Regex ValidItemIdPatternKilled = new Regex("[A-Z0-9]{2}[A-Z2-7]{32}", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static readonly Regex ValidItemIdPattern = new Regex("[A-Z0-9]{2}[A-Z2-7]{32}", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static readonly Guid UseCultureInvariantRegexKillSwitch = Guid.Parse("825a41a9-5e43-425d-a5e6-b972d1d80f28");

	[ClientCallableMethod(OperationType = OperationType.Read, Name = "force303", RequiredRight = ResourceRight.None)]
	public AsynchronousOperationStatus Force303(string target)
	{
		UriBuilder uriBuilder = new UriBuilder(target);
		NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(uriBuilder.Query);
		nameValueCollection.Remove("access_token");
		nameValueCollection.Remove("prooftoken");
		nameValueCollection.Remove("tempauth");
		uriBuilder.Port = -1;
		uriBuilder.Query = nameValueCollection.ToString();
		RESTfulOperationContext current = RESTfulOperationContext.Current;
		if (current != null)
		{
			IRestRequestProcessor restRequestProcessor = current.RequestProcessor as IRestRequestProcessor;
			if (restRequestProcessor.Headers.ContainsKey("Authorization"))
			{
				current.Location = uriBuilder.Uri;
				current.StatusCode = HttpStatusCode.SeeOther;
			}
		}
		string text = uriBuilder.Uri.AbsolutePath.Substring(uriBuilder.Uri.AbsolutePath.LastIndexOf('/') + 1);
		if (!FileServiceHelper.SelectKillSwitchedObject(UseCultureInvariantRegexKillSwitch, "20180410", "UseCultureInvariantRegexKillSwitch", ValidItemIdPattern, ValidItemIdPatternKilled).IsMatch(text))
		{
			text = null;
		}
		AsynchronousOperationStatus asynchronousOperationStatus = new AsynchronousOperationStatus();
		asynchronousOperationStatus.PercentageComplete = 100.0;
		asynchronousOperationStatus.ResourceId = text;
		asynchronousOperationStatus.Status = "completed";
		return asynchronousOperationStatus;
	}
}
