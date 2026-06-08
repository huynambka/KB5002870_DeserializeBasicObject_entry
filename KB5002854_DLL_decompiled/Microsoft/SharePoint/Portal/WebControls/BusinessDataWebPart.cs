using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:BusinessDataWebPart")]
public abstract class BusinessDataWebPart : DataFormWebPart, INamingContainer, IEntityWebPart, IDesignerEventAccessor, IVersioningPersonalizable
{
	private const string LongRunningDisplayArgument = "GetLongRunningUI";

	internal const string O12EntityNamePropertyName = "Entity";

	internal const string O12LobSystemInstanceNamePropertyName = "Application";

	internal const string LobSystemInstanceNamePropertyName = "LobSystemInstanceName";

	internal const string StreamAccessorName = "StreamAccessorName";

	internal const string DownloadExternalDataUrl = "DownloadExternalDataUrl";

	internal const string InvisibleFrame = "InvisibleFrame";

	protected const string WEBPARTPROPERTYCATEGORY = "BusinessDataWebPart";

	public const string ItemConnectionInterfaceName = "BDWP Item";

	private string entityName = string.Empty;

	private string entityNamespace = string.Empty;

	private long entityId;

	private string lobSystemInstanceName = string.Empty;

	private int serializedVersion;

	private bool shouldDisplayAnimation = true;

	private bool shouldDisplayToolBar = true;

	private IMetadataCatalog metadataCatalog;

	private IEntity bdcEntity;

	private ILobSystemInstance lobSystemInstance;

	private bool? shouldDisplayAnimationInRuntime;

	private bool shouldDisplayStreamData = true;

	private string titleField;

	private bool renderingStarted;

	private bool dataFormWebPartCallBackMode;

	private bool entityChanged;

	private StringDictionary properties;

	private bool shouldMarkWebPartDirty;

	private bool? hasTimeBombExpired;

	protected BdcDataSource bdcDataControl;

	protected Table messageTable;

	protected ToolBar actionBar;

	protected LiteralControl MessageControl = new LiteralControl();

	private string sCallBackFunctionInvocation;

	protected bool renderLongRunningUI = true;

	protected string bddwpDiv;

	[DefaultValue("")]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string LobSystemInstanceName
	{
		get
		{
			return lobSystemInstanceName;
		}
		set
		{
			if (lobSystemInstanceName != value)
			{
				if (!string.IsNullOrEmpty(lobSystemInstanceName))
				{
					entityChanged = true;
				}
				lobSystemInstanceName = value;
				lobSystemInstance = null;
				bdcEntity = null;
			}
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public int SerializedVersion
	{
		get
		{
			return serializedVersion;
		}
		set
		{
			serializedVersion = value;
		}
	}

	[DefaultValue("")]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string EntityName
	{
		get
		{
			return entityName;
		}
		set
		{
			if (value != entityName)
			{
				if (!string.IsNullOrEmpty(entityName))
				{
					entityChanged = true;
				}
				entityName = value;
				bdcEntity = null;
			}
		}
	}

	[DefaultValue("")]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string EntityNamespace
	{
		get
		{
			return entityNamespace;
		}
		set
		{
			if (value != entityNamespace)
			{
				if (!string.IsNullOrEmpty(entityNamespace))
				{
					entityChanged = true;
				}
				entityNamespace = value;
				bdcEntity = null;
			}
		}
	}

	[DefaultValue(0)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public long EntityId
	{
		get
		{
			return entityId;
		}
		set
		{
			if (value != entityId)
			{
				if (entityId > 0)
				{
					entityChanged = true;
				}
				entityId = value;
				bdcEntity = null;
			}
		}
	}

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public StringDictionary Properties
	{
		get
		{
			return properties;
		}
		set
		{
			properties = value;
		}
	}

	[DefaultValue(true)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public virtual bool ShouldDisplayToolBar
	{
		get
		{
			return shouldDisplayToolBar;
		}
		set
		{
			shouldDisplayToolBar = value;
		}
	}

	[DefaultValue(true)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public bool ShouldDisplayAnimation
	{
		get
		{
			return shouldDisplayAnimation;
		}
		set
		{
			shouldDisplayAnimation = value;
		}
	}

	[DefaultValue(true)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public bool ShouldDisplayStreamData
	{
		get
		{
			return shouldDisplayStreamData;
		}
		set
		{
			shouldDisplayStreamData = value;
		}
	}

	public override bool AllowXSLTEditing
	{
		get
		{
			if (AllPropertiesSet())
			{
				return ((DataFormWebPart)this).AllowXSLTEditing;
			}
			return false;
		}
	}

	public IEntity BdcEntity
	{
		get
		{
			if (bdcEntity == null && !string.IsNullOrEmpty(EntityName) && !string.IsNullOrEmpty(EntityNamespace))
			{
				if (entityChanged)
				{
					OnEntityChanged();
				}
				bdcEntity = BdcUtility.GetEntity(MetadataCatalog, this);
				if (bdcEntity != null && EntityId != ((IMetadataStruct)bdcEntity).Id)
				{
					entityId = ((IMetadataStruct)bdcEntity).Id;
					if (((WebPart)this).WebPartManager != null)
					{
						((WebPart)this).SetPersonalizationDirty();
					}
					else
					{
						shouldMarkWebPartDirty = true;
					}
				}
			}
			return bdcEntity;
		}
	}

	public ILobSystemInstance LobSystemInstance
	{
		get
		{
			if (lobSystemInstance == null && !string.IsNullOrEmpty(LobSystemInstanceName) && !string.IsNullOrEmpty(EntityName) && !string.IsNullOrEmpty(EntityNamespace) && BdcEntity != null)
			{
				lobSystemInstance = ((IReadOnlyDictionary<string, ILobSystemInstance>)(object)((IDataClass)BdcEntity).GetLobSystem().GetLobSystemInstances())[LobSystemInstanceName];
			}
			return lobSystemInstance;
		}
	}

	public string StyleSheet => ((DataFormWebPart)this).Xsl;

	[Browsable(false)]
	public bool FireInitialRow => false;

	[Browsable(false)]
	public override bool AsyncRefresh
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[Browsable(false)]
	public override bool ManualRefresh
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[Browsable(false)]
	public override bool AutoRefresh
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[Browsable(false)]
	public override bool InitialAsyncDataFetch
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[Browsable(false)]
	public override int AutoRefreshInterval
	{
		get
		{
			return ((DataFormWebPart)this).AutoRefreshInterval;
		}
		set
		{
			((DataFormWebPart)this).AutoRefreshInterval = value;
		}
	}

	protected bool HasTimeBombExpired
	{
		get
		{
			if (!hasTimeBombExpired.HasValue)
			{
				hasTimeBombExpired = BdcUtility.HasTimeBombDetonatedForBdcWebParts();
			}
			return hasTimeBombExpired.Value;
		}
	}

	protected IMetadataCatalog MetadataCatalog
	{
		get
		{
			if (metadataCatalog == null)
			{
				metadataCatalog = BdcUtility.GetMetadataCatalog();
			}
			return metadataCatalog;
		}
	}

	protected string TitleField
	{
		get
		{
			if (titleField == null)
			{
				INamedPropertyDictionary val = ((IMetadataObject)BdcEntity).GetProperties();
				if (((IReadOnlyDictionary<string, object>)(object)val).ContainsKey("Title"))
				{
					titleField = (string)((IReadOnlyDictionary<string, object>)(object)val)["Title"];
				}
			}
			return titleField;
		}
	}

	protected bool ShouldDisplayAnimationInRuntime
	{
		get
		{
			if (!shouldDisplayAnimationInRuntime.HasValue)
			{
				shouldDisplayAnimationInRuntime = !((Control)this).DesignMode && ShouldDisplayAnimation && AllPropertiesSet() && ShouldEnableDataSource() && !HasTimeBombExpired;
			}
			return shouldDisplayAnimationInRuntime.Value;
		}
	}

	protected override bool ShouldToolPartShowParameterBindings => false;

	public BusinessDataWebPart()
	{
		((DataFormWebPart)this).DataSourceID = "";
		((DataFormWebPart)this).DataSource = null;
		((WebPart)this).UseDefaultStyles = false;
		((DataFormWebPart)this).NoDefaultStyle = "TRUE";
		properties = new StringDictionary();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override bool RequiresWebPartClientScript()
	{
		return true;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void IDesignerEventAccessor.OnDesignerLoad(EventArgs e)
	{
		((Control)(object)this).OnLoad(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void IDesignerEventAccessor.OnDesignerPreRender(EventArgs e)
	{
		((Control)(object)this).OnPreRender(e);
	}

	void IVersioningPersonalizable.Load(IDictionary unknownProperties)
	{
		if (UpgradeOrphanedProperties(unknownProperties))
		{
			ShouldDisplayStreamData = false;
			shouldMarkWebPartDirty = true;
		}
	}

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string GetDesignTimeHtml()
	{
		string empty = string.Empty;
		if (((Control)this).DesignMode)
		{
			return ((DataFormWebPart)this).GetDesignTimeHtml();
		}
		if (((DataFormWebPart)this).AllowXSLTEditing)
		{
			return ((DataFormWebPart)this).GetDesignTimeHtml();
		}
		if (((WebPart)this).Zone == null)
		{
			return GetPreviewHtml();
		}
		return ((DataFormWebPart)this).GetDesignTimeHtml();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string LoadResource(string strId)
	{
		string stringByStringId = StringResourceManager.GetStringByStringId(strId);
		if (stringByStringId == null)
		{
			return ((DataFormWebPart)this).LoadResource(strId);
		}
		return stringByStringId;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override bool ShouldConsumeParameters()
	{
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override bool ShouldProvideRows()
	{
		return false;
	}

	protected virtual string GetPreviewHtml()
	{
		return WCUtil.Text((LocStringId)6172);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		if (HasTimeBombExpired)
		{
			OverrideMessage(StringResourceManager.GetString((LocStringId)7101), isError: true, encode: false);
			return;
		}
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((Control)(object)this).Page.GetType(), "DownloadExternalDataScripts", GetDownloadExternalDataScripts());
		if (ShouldDisplayAnimationInRuntime && renderLongRunningUI)
		{
			bddwpDiv = "bddwpDiv_" + ((Control)(object)this).ClientID;
			sCallBackFunctionInvocation = ((Control)(object)this).Page.ClientScript.GetCallbackEventReference((Control)(object)this, "arg", bddwpDiv + "showData", "context", "OnError", useAsync: true);
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((Control)(object)this).Page.GetType(), bddwpDiv + "GetData", GetScriptForCallBack());
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((Control)(object)this).Page.GetType(), "OnError", GetScriptForOnError());
			return;
		}
		string text = null;
		try
		{
			renderingStarted = true;
			if (!AllPropertiesSet())
			{
				((DataFormWebPart)this).DataSourceID = "";
				((DataFormWebPart)this).DataSource = null;
				OverrideMessage(PropertiesNeededMessageHtml(), isError: false, encode: false);
				((DataFormWebPart)this).OnPreRender(e);
				return;
			}
			((DataFormWebPart)this).SetDataSourceProperties();
			try
			{
				bdcDataControl.OpenConnection();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(947206241u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, ex.ToString());
				text = ConstructErrorMessage(ex, execution: true);
			}
			((Control)(object)this).Controls.Clear();
			((DataFormWebPart)this).ForceTransformRerun();
			((DataFormWebPart)this).OnPreRender(e);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(913388664u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exception in BusinessDataWebPart.OnPreRender: " + ex2.ToString());
			text = ConstructErrorMessage(ex2, execution: true);
		}
		if (text != null)
		{
			OverrideMessage(text, isError: true, encode: false);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnUnload(EventArgs e)
	{
		if (bdcDataControl != null)
		{
			bdcDataControl.CloseConnection();
		}
		((WebPart)this).OnUnload(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter output)
	{
		bool flag = true;
		try
		{
			if (renderLongRunningUI && ShouldDisplayAnimationInRuntime)
			{
				LiteralControl literalControl = new LiteralControl("<div id=\"" + bddwpDiv + "\">");
				literalControl.RenderControl(output);
				if (actionBar != null && ShouldDisplayToolBar)
				{
					((Control)(object)actionBar).RenderControl(output);
				}
				string text = "<img src='" + ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "CRPERSPC.GIF") + "' alt='" + StringResourceManager.GetString((LocStringId)6000) + "' style='border-width:0px;' />";
				LiteralControl literalControl2 = new LiteralControl(text + "</div>");
				literalControl2.RenderControl(output);
				flag = false;
			}
			else if (AllPropertiesSet())
			{
				bdcDataControl.CloseConnection();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(913388665u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exception in BusinessDataWebPart.RenderWebPart: " + ex.ToString());
			OverrideMessage(ConstructErrorMessage(ex, execution: true), isError: true, encode: false);
		}
		finally
		{
			if (flag)
			{
				((DataFormWebPart)this).RenderWebPart(output);
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override bool HandleRuntimeException(Exception ex)
	{
		ULS.SendTraceTag(926508653u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exception handed to HandleRuntimeException.HandleException " + ex.ToString());
		OverrideMessage(ConstructErrorMessage(ex, execution: true), isError: true, encode: false);
		return true;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override bool HandleXslException(Exception ex)
	{
		ULS.SendTraceTag(926508654u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exception handed to HandleXslException.HandleException " + ex.ToString());
		return false;
	}

	protected string ConstructErrorMessage(Exception ex, bool execution)
	{
		string empty = string.Empty;
		if (ex is FormatException)
		{
			empty = WCUtil.Text((LocStringId)5946);
			return BdcUtility.AppendCorrelationIdLine(empty);
		}
		if (ex is MetadataObjectNotFoundException)
		{
			string showToolPaneHtml = GetShowToolPaneHtml();
			empty = WCUtil.Text((LocStringId)6302) + showToolPaneHtml + WCUtil.Text((LocStringId)6169);
			return BdcUtility.AppendCorrelationIdLine(empty);
		}
		return BdcUtility.ConstructErrorMessage(ex, lobSystemInstance, bdcEntity, execution, displayCredentialsLink: true);
	}

	protected void SetMessageWithoutOverriding(string strMessage, bool IsError, bool encode)
	{
		if (string.IsNullOrEmpty(MessageControl.Text))
		{
			OverrideMessage(strMessage, IsError, encode);
		}
	}

	protected void OverrideMessage(string message, bool isError, bool encode)
	{
		if (encode)
		{
			message = SPHttpUtility.HtmlEncode(message);
		}
		if (isError)
		{
			message = "<span id=\"" + ((Control)(object)this).ClientID + "BdwpErrorMessageSpan\" class=\"ms-error\">" + message + "</span>";
		}
		MessageControl.Text = message;
	}

	protected void AddMessageControl()
	{
		messageTable = new Table();
		messageTable.EnableViewState = false;
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		tableCell.CssClass = "ms-WPBody";
		tableCell.Controls.Add(MessageControl);
		tableRow.Cells.Add(tableCell);
		messageTable.Rows.Add(tableRow);
		((Control)(object)this).Controls.Add(messageTable);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		if (!AllPropertiesSet())
		{
			((DataFormWebPart)this).DataSourceID = "";
			((DataFormWebPart)this).DataSource = null;
			if (((DataFormWebPart)this).Xsl == null)
			{
				((DataFormWebPart)this).Xsl = "<xsl:stylesheet version=\"1.0\" xmlns:xsl=\"http://www.w3.org/1999/XSL/Transform\"></xsl:stylesheet>";
			}
		}
		base._assemblyReferences = new string[1];
		base._assemblyReferences[0] = "<%@ Register TagPrefix=\"SharePoint\" Namespace=\"Microsoft.Sharepoint.WebControls\" Assembly=\"Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c\" %>";
		((DataFormWebPart)this).CreateChildControls();
	}

	protected virtual bool AllPropertiesSet()
	{
		if (!HasTimeBombExpired && !string.IsNullOrEmpty(LobSystemInstanceName) && !string.IsNullOrEmpty(EntityName))
		{
			return !string.IsNullOrEmpty(EntityNamespace);
		}
		return false;
	}

	protected virtual void OnEntityChanged()
	{
		entityChanged = false;
	}

	protected virtual string PropertiesNeededMessageHtml()
	{
		if (((WebPart)this).Zone != null)
		{
			return GetShowToolPaneHtml() + WCUtil.Text((LocStringId)6085);
		}
		return WCUtil.Text((LocStringId)6086);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void SetDataSourceProperties()
	{
		bdcDataControl.LobSystemInstanceName = LobSystemInstanceName;
		bdcDataControl.EntityName = EntityName;
		bdcDataControl.EntityNamespace = EntityNamespace;
		bdcDataControl.EntityId = EntityId;
		((Control)(object)bdcDataControl).ID = "BdcDataSource" + ((Control)(object)this).ClientID;
		((DataFormWebPart)this).DataSource = (IDataSource)bdcDataControl;
		bdcDataControl.Enabled = ShouldEnableDataSource() && (renderingStarted || dataFormWebPartCallBackMode);
	}

	protected abstract bool ShouldEnableDataSource();

	protected string GetConnectionItemsNeededMessage()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(StringResourceManager.GetString((LocStringId)6141));
		SPWebPartManager val = (SPWebPartManager)WebPartManager.GetCurrentWebPartManager(((Control)(object)this).Page);
		foreach (WebPartConnection connection in ((WebPartManager)(object)val).Connections)
		{
			if (connection.Consumer.Equals(this))
			{
				stringBuilder.Append("<br>&nbsp;&nbsp;");
				stringBuilder.Append(SPHttpUtility.HtmlEncode(connection.Provider.Title));
			}
		}
		return stringBuilder.ToString();
	}

	protected abstract string GetDefaultXsl();

	protected override void ModifyXsltArgumentList(ArgumentClassWrapper argList)
	{
		argList.AddParameter("IsRTL", string.Empty, (object)(CultureInfo.CurrentCulture.TextInfo.IsRightToLeft ? "true" : string.Empty));
		argList.AddParameter("CurrentLCID", string.Empty, (object)CultureInfo.CurrentCulture.LCID.ToString(CultureInfo.InvariantCulture));
		argList.AddParameter("DownloadStreamText", string.Empty, (object)StringResourceManager.GetString((LocStringId)6105));
		((DataFormWebPart)this).ModifyXsltArgumentList(argList);
	}

	protected virtual bool UpgradeOrphanedProperties(IDictionary unknownProperties)
	{
		bool result = false;
		foreach (DictionaryEntry unknownProperty in unknownProperties)
		{
			string text = (string)unknownProperty.Key;
			if (text == "Entity")
			{
				EntityName = (string)unknownProperty.Value;
				result = true;
			}
			else if (text == "Application")
			{
				LobSystemInstanceName = (string)unknownProperty.Value;
				result = true;
			}
		}
		if (string.IsNullOrEmpty(EntityNamespace) && !string.IsNullOrEmpty(LobSystemInstanceName))
		{
			ILobSystem lobSystemOfInstanceBeforeUpgrade = BdcUtility.GetLobSystemOfInstanceBeforeUpgrade(LobSystemInstanceName);
			if (lobSystemOfInstanceBeforeUpgrade != null)
			{
				EntityNamespace = ((IMetadataStruct)lobSystemOfInstanceBeforeUpgrade).Name;
				result = true;
			}
		}
		return result;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		((DataFormWebPart)this).OnLoad(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override bool ConnectToDataSourceControl()
	{
		if (AllPropertiesSet() && bdcDataControl != null && !string.IsNullOrEmpty(bdcDataControl.LobSystemInstanceName) && !string.IsNullOrEmpty(bdcDataControl.EntityName) && !string.IsNullOrEmpty(bdcDataControl.EntityNamespace))
		{
			return ((DataFormWebPart)this).ConnectToDataSourceControl();
		}
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		((WebPart)this).OnInit(e);
		if (((CollectionBase)(object)((DataFormWebPart)this).DataSources).Count == 0 || !(((DataFormWebPart)this).DataSources[0] is BdcDataSource))
		{
			bdcDataControl = new BdcDataSource();
		}
		else
		{
			bdcDataControl = (BdcDataSource)((DataFormWebPart)this).DataSources[0];
		}
		bdcDataControl.Enabled = false;
		if (shouldMarkWebPartDirty && ((WebPart)this).WebPartManager != null)
		{
			((WebPart)this).SetPersonalizationDirty();
			shouldMarkWebPartDirty = false;
		}
	}

	private static string GetDownloadExternalDataScripts()
	{
		return "\r\n\r\n    function DownloadExternalData(streamAccessorName, itemId, url)\r\n    {\r\n        var iFrameName = streamAccessorName + itemId + 'DownloadFrame'; // magic keyword to find the iframe\r\n        var iFrame = document.getElementById(iFrameName);\r\n        // Navigate to download url in the iFrame\r\n        iFrame.src = url;\r\n    }\r\n\r\n";
	}

	private string GetScriptForCallBack()
	{
		return " \r\nfunction " + bddwpDiv + "doCallback()\r\n{\r\n    if (typeof(EscapeFormAction) == \"function\")\r\n      EscapeFormAction();\r\n    var arg = 'GetLongRunningUI';\r\n    var div = document.getElementById('" + bddwpDiv + "');\r\n    var context = '';\r\n    if(div != null)\r\n    {\r\n        " + sCallBackFunctionInvocation + ";\r\n    }\r\n}\r\n\r\nfunction " + bddwpDiv + "showData(htmlToRender, context) \r\n{\r\n    document.getElementById('" + bddwpDiv + "').innerHTML = htmlToRender;\r\n}\r\n\r\nif(window.addEventListener)\r\n{\r\n    var eventToHook = browseris.nav ? 'DOMContentLoaded' : 'load';\r\n    window.addEventListener(eventToHook, " + bddwpDiv + "doCallback, false);\r\n}\r\nelse if(window.attachEvent)\r\n{\r\n    window.attachEvent('onload', " + bddwpDiv + "doCallback);\r\n}";
	}

	private string GetScriptForOnError()
	{
		return "\r\n                function OnError(message, context) \r\n                {\r\n                    alert('An unhandled exception has occurred:' + message);\r\n                }";
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string GetCallbackResult()
	{
		dataFormWebPartCallBackMode = true;
		string text = ((DataFormWebPart)this).GetCallbackResult();
		dataFormWebPartCallBackMode = false;
		if (string.IsNullOrEmpty(text))
		{
			text = InvokeCallbackEvent(base.eventArgument);
		}
		return text;
	}

	protected string InvokeCallbackEvent(string eventArgument)
	{
		string result = string.Empty;
		if (string.Equals(eventArgument, "GetLongRunningUI", StringComparison.Ordinal))
		{
			StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
			HtmlTextWriter writer = new HtmlTextWriter(stringWriter);
			renderLongRunningUI = false;
			((Control)(object)this).EnsureChildControls();
			RecursiveOnPreRender();
			((Control)(object)this).RenderControl(writer);
			result = stringWriter.ToString();
		}
		return result;
	}

	internal virtual bool CanConnect(bool isProvider)
	{
		return AllPropertiesSet();
	}

	internal void ClearXslCache()
	{
		((DataFormWebPart)this).ResetXslCache();
	}

	internal static Control FindControl(ControlCollection controls, string controlId)
	{
		Control control = null;
		foreach (Control control4 in controls)
		{
			if (string.Equals(control4.ID, controlId, StringComparison.Ordinal))
			{
				control = control4;
				break;
			}
		}
		if (control == null)
		{
			foreach (Control control5 in controls)
			{
				control = FindControl(control5.Controls, controlId);
				if (control != null)
				{
					break;
				}
			}
		}
		return control;
	}

	internal abstract IView GetBdcView();

	internal abstract IMethodInstance GetMethodInstanceToExecute();

	internal string GetShowToolPaneHtml()
	{
		string result = string.Empty;
		if (((WebPart)this).Zone != null)
		{
			result = "<a href=\"#\" onclick=\"" + ToolPane.GetShowToolPaneEvent((WebPart)(object)this, WebPartManager.EditDisplayMode) + "\" id = \"" + ((Control)(object)this).ClientID + "_OpenToolPane\">";
			result += WCUtil.Text((LocStringId)6168);
			result += "</a>";
		}
		return result;
	}

	private void RecursiveOnPreRender()
	{
		MethodInfo method = typeof(Control).GetMethod("OnPreRender", BindingFlags.Instance | BindingFlags.NonPublic, null, new Type[1] { typeof(EventArgs) }, null);
		RecursiveOnPreRender((Control)(object)this, method, new object[1]
		{
			new EventArgs()
		});
	}

	private static void RecursiveOnPreRender(Control control, MethodInfo mi, object[] args)
	{
		mi.Invoke(control, args);
		foreach (Control control2 in control.Controls)
		{
			RecursiveOnPreRender(control2, mi, args);
		}
	}
}
