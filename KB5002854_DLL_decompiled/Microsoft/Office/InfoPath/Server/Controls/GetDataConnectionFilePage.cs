using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.InfoPath.Server.Controls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class GetDataConnectionFilePage : ProcessRequestPageBase, IHttpHandler, IRequiresCultureInfo
{
	internal sealed class Parameters
	{
		private Dictionary<string, string> _parameters;

		internal string this[string parameterName]
		{
			get
			{
				return _parameters[parameterName];
			}
			set
			{
				_parameters[parameterName] = value;
			}
		}

		internal bool HasEmptyParameters
		{
			get
			{
				foreach (string value in _parameters.Values)
				{
					if (string.IsNullOrEmpty(value))
					{
						return true;
					}
				}
				return false;
			}
		}

		internal Parameters(string[] parameterNames)
		{
			_parameters = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			foreach (string key in parameterNames)
			{
				_parameters.Add(key, string.Empty);
			}
		}

		internal bool Contains(string parameterName)
		{
			return _parameters.ContainsKey(parameterName);
		}
	}

	internal const string _udc = "udc";

	internal const string _urn = "urn";

	internal const string _version = "version";

	bool IHttpHandler.IsReusable => true;

	public bool RequiresCultureInfo
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return false;
		}
	}

	private static void SetFailureStatus(HttpResponse response)
	{
		response.Clear();
		response.StatusCode = 403;
	}

	protected internal override void ProcessRequestInternal(HttpContext context)
	{
		Parameters parameters = new Parameters(new string[3] { "udc", "urn", "version" });
		if (context == null || context.Response == null || context.Request == null || context.Request.QueryString == null)
		{
			throw new ArgumentNullException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.OMNullArgument));
		}
		NameValueCollection queryString = context.Request.QueryString;
		foreach (string item in queryString)
		{
			if (parameters.Contains(item) && string.IsNullOrEmpty(parameters[item]))
			{
				string[] values = queryString.GetValues(item);
				if (values.Length == 1)
				{
					parameters[item] = values[0];
					continue;
				}
				SetFailureStatus(context.Response);
				return;
			}
			SetFailureStatus(context.Response);
			return;
		}
		if (parameters.HasEmptyParameters)
		{
			SetFailureStatus(context.Response);
			return;
		}
		string text2 = HandleRequest(parameters["udc"], parameters["urn"], parameters["version"]);
		if (string.IsNullOrEmpty(text2))
		{
			SetFailureStatus(context.Response);
			return;
		}
		context.Response.Write(text2);
		context.Response.ContentType = "text/xml";
		context.Response.StatusCode = 200;
	}

	internal static string HandleRequest(string udc, string urn, string version)
	{
		FormTemplate formTemplate = null;
		FormsService formsService = FormsService.TryGetLocal();
		if ((SPPersistedObject)(object)formsService == (SPPersistedObject)null)
		{
			return null;
		}
		SiteAndWebCache siteAndWebCache = SiteAndWebCache.Fetch();
		SPSite site = siteAndWebCache.EnsureRequestSite();
		foreach (FormTemplate item in (SPPersistedObjectCollection<FormTemplate>)(object)formsService.FormTemplates)
		{
			if (item.FormId == urn && (item.WorkflowEnabled || item.IsActivatedOnSite(site)))
			{
				formTemplate = item;
				break;
			}
		}
		if ((SPPersistedObject)(object)formTemplate == (SPPersistedObject)null)
		{
			return null;
		}
		if (!formTemplate.WorkflowEnabled)
		{
			Uri absoluteUrl = formTemplate.GetAbsoluteUrl(site);
			using (new AllowAccessDeniedException(allowAccessDenied: true))
			{
				InfoPathException error;
				SiteAndWebCache.FileRecord fileRecord = siteAndWebCache.EnsureFileAndCheckAcl(absoluteUrl.AbsoluteUri, absoluteUrl.AbsoluteUri, InfoPathResourceManager.Ids.FormInvocationCantAccessXml, InfoPathResourceManager.Ids.FormInvocationCantFindXml, out error);
				SPFile sPFileFromFileRecord = SiteAndWebCache.GetSPFileFromFileRecord(fileRecord);
				if (sPFileFromFileRecord == null || (sPFileFromFileRecord.InDocumentLibrary && sPFileFromFileRecord.Item != null && !((SPSecurableObject)sPFileFromFileRecord.Item).DoesUserHavePermissions((SPBasePermissions)32)))
				{
					return null;
				}
			}
		}
		bool flag = false;
		foreach (KeyValuePair<string, FormTemplate.TemplateInformation> solutionVersion in formTemplate.SolutionVersions)
		{
			FormTemplate.TemplateInformation value = solutionVersion.Value;
			if (string.CompareOrdinal(value.Version, version) != 0)
			{
				continue;
			}
			foreach (string dataConnectionFileReference in value.DataConnectionFileReferences)
			{
				if (string.Compare(dataConnectionFileReference, udc, StringComparison.OrdinalIgnoreCase) == 0)
				{
					flag = true;
					break;
				}
			}
			break;
		}
		if (!flag)
		{
			return null;
		}
		DataConnectionFile dataConnectionFile;
		try
		{
			dataConnectionFile = ((SPPersistedObjectCollection<DataConnectionFile>)(object)formsService.DataConnectionFiles)[udc];
		}
		catch (KeyNotFoundException)
		{
			return null;
		}
		if (!dataConnectionFile.WebAccessible)
		{
			return null;
		}
		return dataConnectionFile.Xml;
	}
}
