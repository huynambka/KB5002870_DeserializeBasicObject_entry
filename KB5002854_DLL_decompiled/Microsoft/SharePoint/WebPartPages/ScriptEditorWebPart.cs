using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SupportsAttributeMarkup(false)]
public sealed class ScriptEditorWebPart : System.Web.UI.WebControls.WebParts.WebPart
{
	private const string HiddenFieldSuffix = "scriptcontent";

	private const string DisableXssAuditorHeaderName = "X-XSS-Protection";

	private const string DisableXssAuditorHeaderValue = "0";

	private string _content;

	private HtmlGenericControl _renderRegion = new HtmlGenericControl();

	private static object _wpIdsLock = new object();

	private static Dictionary<Guid, string> wpIds = new Dictionary<Guid, string>();

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string Content
	{
		get
		{
			return _content;
		}
		set
		{
			_content = value ?? string.Empty;
		}
	}

	internal static string WebPartAdderId
	{
		get
		{
			lock (_wpIdsLock)
			{
				string scriptWebPartId;
				try
				{
					SPSite site = SPContext.Current.Site;
					if (!wpIds.TryGetValue(site.ID, out scriptWebPartId))
					{
						SPSecurity.RunWithElevatedPrivileges(delegate
						{
							using SPSite sPSite = new SPSite(site.ID);
							using SPWeb sPWeb = sPSite.RootWeb;
							SPDocumentLibrary sPDocumentLibrary = (SPDocumentLibrary)sPWeb.GetCatalog(SPListTemplateType.WebPartCatalog);
							SPFile file = sPWeb.GetFile(SPResourcePath.Concat(sPDocumentLibrary.RootFolder.ServerRelativePath, SPResourcePath.FromDecodedUrl("/msscripteditor.webpart")));
							if (file != null && file.Exists && file.Item != null)
							{
								scriptWebPartId = string.Concat(sPDocumentLibrary.ID, "=", file.Item.UniqueId);
							}
							else
							{
								ULS.SendTraceTag(70937u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Unable to locate the WebPartAdderId for the ScriptEditorWebPart.");
							}
						});
						if (!string.IsNullOrEmpty(scriptWebPartId))
						{
							wpIds[site.ID] = scriptWebPartId;
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(70938u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Unable to locate the WebPartAdderId for the ScriptEditorWebPart. Details: {0}", ex.ToString());
					throw;
				}
				return scriptWebPartId;
			}
		}
	}

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public ScriptEditorWebPart()
	{
		if (Title.Length == 0)
		{
			Title = WebPartPageResource.GetString("DefaultScriptEditorWebPartTitle");
		}
		if (Description.Length == 0)
		{
			Description = WebPartPageResource.GetString("DefaultScriptEditorWebPartDescription");
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		Controls.Add(_renderRegion);
		base.OnLoad(e);
		if (Page != null && Page.IsPostBack && !SPUtility.ValidateFormDigest())
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "PageSecurityValidationFailed"));
		}
		Context.Response.AddHeader("X-XSS-Protection", "0");
		SPWebPartManager sPWebPartManager = (SPWebPartManager)WebPartManager.GetCurrentWebPartManager(Page);
		string hiddenFieldName = GetHiddenFieldName();
		bool flag = sPWebPartManager?.IsAllowedToScript(this) ?? false;
		string value = SPRequestParameterUtility.GetValue<string>(Page.Request, hiddenFieldName, SPRequestParameterSource.Form);
		if (value != null && _content != value)
		{
			try
			{
				if (sPWebPartManager != null && flag)
				{
					_content = value;
					Guid storageKey = sPWebPartManager.GetStorageKey(this);
					sPWebPartManager.SaveChanges(storageKey);
				}
			}
			catch (Exception ex)
			{
				Label label = new Label();
				label.Text = ex.Message;
				Controls.Add(label);
				ULS.SendTraceTag(70936u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Exception thrown while saving the contents of the ScriptEditorWebPart. Details: {0}", ex.ToString());
			}
		}
		string value2 = string.Empty;
		if (_content != null)
		{
			int length = Math.Min(_content.Length, 500);
			value2 = _content.Substring(0, length);
		}
		SPUserEngagement.WriteLog("ScriptEditorWebPartOnLoad", new Dictionary<string, object> { { "Content", value2 } });
		_renderRegion.TagName = "DIV";
		_renderRegion.Attributes["class"] = "ms-rte-embedcode ms-rte-embedwp";
		_renderRegion.InnerHtml = _content;
		if (ShowScriptEditable(sPWebPartManager))
		{
			SPPageContentManager.RegisterHiddenField(Page, hiddenFieldName, _content);
			ScriptLink.RegisterScriptAfterUI(Page, "SP.UI.Rte.js", localizable: false);
			ScriptLink.RegisterScriptAfterUI(Page, "SP.js", localizable: false);
			ScriptLink.RegisterScriptAfterUI(Page, "SP.Runtime.js", localizable: false);
			_renderRegion.Attributes["InputField"] = hiddenFieldName;
			if (!flag)
			{
				_renderRegion.Attributes["EditEnabled"] = "False";
			}
			string script = string.Format(CultureInfo.InvariantCulture, "ExecuteOrDelayUntilScriptLoaded( \r\n                                        function()\r\n                                        {{\r\n                                            RTE.EmbeddingMethods.moveBoxToEdit('{0}');\r\n                                        }}, \"{1}\");", new object[2]
			{
				SPHttpUtility.EcmaScriptStringLiteralEncode(_renderRegion.ClientID),
				"SP.UI.Rte.js"
			});
			SPPageContentManager.RegisterStartupScript(Page, GetType(), "edit" + _renderRegion.ClientID, script);
		}
	}

	private bool InEditMode(SPWebPartManager manager)
	{
		if (manager == null || base.IsStandalone)
		{
			return false;
		}
		WebPartDisplayMode displayMode = manager.GetDisplayMode();
		return displayMode.AllowPageDesign;
	}

	private bool ShowScriptEditable(SPWebPartManager manager)
	{
		if (SPContext.Current.Web.UIVersion > 4)
		{
			return InEditMode(manager);
		}
		return false;
	}

	private string GetHiddenFieldName()
	{
		string text = ID.Substring(ID.Length - 36);
		return text.Replace('_', '-') + "scriptcontent";
	}
}
