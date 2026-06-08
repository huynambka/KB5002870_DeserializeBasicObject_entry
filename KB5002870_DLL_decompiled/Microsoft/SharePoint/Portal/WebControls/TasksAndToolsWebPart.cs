using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using System.Xml.XPath;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[CLSCompliant(false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:sharepoint:TasksAndToolsWebPart")]
public class TasksAndToolsWebPart : DataFormWebPart
{
	private enum TasksAndToolsWebPartStatus
	{
		Normal,
		NoBinding,
		CaughtException,
		RuntimeException,
		XslException
	}

	private const string IsUICultureRTLVariableName = "tasksAndtools_IsRTL";

	private const string TasksAndToolsWidthVariableName = "tasksAndTools_Width";

	private const string TasksAndToolsWebPartID = "tasksAndTools_WebpartID";

	private string webUrl = "";

	private string listName = "";

	private string filterField = "";

	private string filterValue = "";

	private string dropdownWidth = "";

	private string runtimeExceptionMessage = "";

	private TasksAndToolsWebPartStatus status;

	[DefaultValue("")]
	[ManagedLink]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string TasksAndToolsWebUrl
	{
		get
		{
			return webUrl;
		}
		set
		{
			webUrl = value;
		}
	}

	[DefaultValue("")]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string TasksAndToolsListName
	{
		get
		{
			return listName;
		}
		set
		{
			listName = value;
		}
	}

	[DefaultValue("")]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string FilterCategory
	{
		get
		{
			return filterField;
		}
		set
		{
			filterField = value;
		}
	}

	[DefaultValue("")]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string FilterFieldValue
	{
		get
		{
			return filterValue;
		}
		set
		{
			filterValue = value;
		}
	}

	[DefaultValue("")]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string TasksAndToolsWidth
	{
		get
		{
			return dropdownWidth;
		}
		set
		{
			dropdownWidth = value;
		}
	}

	public TasksAndToolsWebPart()
	{
		((Control)this).Init += Init_Handler;
	}

	private void Init_Handler(object objSender, EventArgs ea)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override ToolPart[] GetToolParts()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		return (ToolPart[])(object)new ToolPart[3]
		{
			new TasksAndToolsWebPartToolPart(),
			(ToolPart)new CustomPropertyToolPart(),
			(ToolPart)new WebPartToolPart()
		};
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override bool HandleRuntimeException(Exception ex)
	{
		ULS.SendTraceTag(947206264u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.High, "TasksAndTools WebPart: Exception handed to HandleRuntimeException.HandleException " + ex.ToString());
		if (ex is ArgumentNullException { ParamName: "webNode" })
		{
			status = TasksAndToolsWebPartStatus.NoBinding;
			return true;
		}
		if (ex is ArgumentException ex3)
		{
			runtimeExceptionMessage = ex3.Message;
		}
		status = TasksAndToolsWebPartStatus.RuntimeException;
		return true;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override bool HandleXslException(Exception ex)
	{
		ULS.SendTraceTag(947206265u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.High, "TasksAndTools WebPart: Exception handed to HandleXslException.HandleException " + ex.ToString());
		status = TasksAndToolsWebPartStatus.XslException;
		return true;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		//IL_00b1: Expected O, but got Unknown
		CssRegistration.Register("core.css");
		try
		{
			if (string.IsNullOrEmpty(TasksAndToolsWebUrl))
			{
				status = TasksAndToolsWebPartStatus.NoBinding;
			}
			if (string.IsNullOrEmpty(TasksAndToolsListName))
			{
				status = TasksAndToolsWebPartStatus.NoBinding;
			}
			if (string.IsNullOrEmpty(FilterCategory))
			{
				status = TasksAndToolsWebPartStatus.NoBinding;
			}
			if (string.IsNullOrEmpty(FilterFieldValue))
			{
				status = TasksAndToolsWebPartStatus.NoBinding;
			}
			if (status == TasksAndToolsWebPartStatus.Normal)
			{
				((DataFormWebPart)this).CreateChildControls();
			}
			else
			{
				ULS.SendTraceTag(946433395u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.Medium, "TasksAndToolsWP: Webpart status is not normal. Skipping base.CreateChildControls");
			}
		}
		catch (InvalidOperationException ex)
		{
			ULS.SendTraceTag(926509112u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.Medium, "TasksAndToolsWP::DataBind() caught exception: " + ex.Message);
			status = TasksAndToolsWebPartStatus.CaughtException;
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			ULS.SendTraceTag(926509113u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.Medium, "TasksAndToolsWP::DataBind() caught exception: " + ((Exception)(object)ex3).Message);
			status = TasksAndToolsWebPartStatus.CaughtException;
		}
		catch (ArgumentException ex4)
		{
			ULS.SendTraceTag(926509153u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.Medium, "TasksAndToolsWP::DataBind() caught exception: " + ex4.Message);
			status = TasksAndToolsWebPartStatus.CaughtException;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void DataBind()
	{
		//IL_0037: Expected O, but got Unknown
		try
		{
			((DataFormWebPart)this).DataBind();
		}
		catch (InvalidOperationException ex)
		{
			ULS.SendTraceTag(926509154u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.Medium, "TasksAndToolsWP::DataBind() caught exception: " + ex.Message);
			status = TasksAndToolsWebPartStatus.CaughtException;
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			ULS.SendTraceTag(926509155u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.Medium, "TasksAndToolsWP::DataBind() caught exception: " + ((Exception)(object)ex3).Message);
			status = TasksAndToolsWebPartStatus.CaughtException;
		}
		catch (ArgumentException ex4)
		{
			ULS.SendTraceTag(926509156u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.Medium, "TasksAndToolsWP::DataBind() caught exception: " + ex4.Message);
			status = TasksAndToolsWebPartStatus.CaughtException;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter writer)
	{
		switch (status)
		{
		case TasksAndToolsWebPartStatus.Normal:
			((DataFormWebPart)this).RenderWebPart(writer);
			break;
		case TasksAndToolsWebPartStatus.NoBinding:
			SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7126), (TextWriter)writer);
			break;
		case TasksAndToolsWebPartStatus.CaughtException:
			SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)6508), (TextWriter)writer);
			break;
		case TasksAndToolsWebPartStatus.RuntimeException:
			if (!string.IsNullOrEmpty(runtimeExceptionMessage))
			{
				SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)7324), new object[1] { runtimeExceptionMessage }), (TextWriter)writer);
			}
			else
			{
				SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7242), (TextWriter)writer);
			}
			break;
		case TasksAndToolsWebPartStatus.XslException:
			SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7243), (TextWriter)writer);
			break;
		default:
			ULS.SendTraceTag(926509157u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.Medium, "TasksAndToolsWP: Unsupported webpart status...");
			break;
		}
	}

	protected override bool ConnectToDataSourceControl()
	{
		return ((DataFormWebPart)this).ConnectToDataSourceControl();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		((WebPart)this).OnInit(e);
		ScriptLink.Register(((Control)(object)this).Page, "portal.js", false);
		ObjectCacheDataSource objectCacheDataSource = new ObjectCacheDataSource();
		objectCacheDataSource.WebUrl = TasksAndToolsWebUrl;
		objectCacheDataSource.ListName = TasksAndToolsListName;
		objectCacheDataSource.SelectCommand = "<View><ViewFields><FieldRef Name=\"Title\" /><FieldRef Name=\"URL\" /></ViewFields><Query><Where><Eq><FieldRef Name=\"" + FilterCategory + "\"/><Value Type=\"Text\">" + FilterFieldValue + "</Value></Eq></Where></Query></View>";
		((DataFormWebPart)this).DataSource = objectCacheDataSource;
	}

	protected override XPathNavigator GetXPathNavigator(string viewPath)
	{
		ObjectCacheDataSource objectCacheDataSource = ((DataFormWebPart)this).DataSource as ObjectCacheDataSource;
		return objectCacheDataSource.GetView().GetXPathNavigator(null);
	}

	protected override void ModifyXsltArgumentList(ArgumentClassWrapper argList)
	{
		TasksAndToolsRuntime tasksAndToolsRuntime = new TasksAndToolsRuntime(this);
		argList.AddExtensionObject("http://schemas.microsoft.com/WebParts/v3/TasksAndTools/runtime", (object)tasksAndToolsRuntime);
		argList.SetParameter("tasksAndtools_IsRTL", string.Empty, (object)SiteInfo.IsUICultureRTL);
		argList.SetParameter("tasksAndTools_Width", string.Empty, (object)TasksAndToolsWidth);
		if (((Control)(object)this).ID != null)
		{
			argList.SetParameter("tasksAndTools_WebpartID", string.Empty, (object)((Control)(object)this).ID);
		}
		((DataFormWebPart)this).ModifyXsltArgumentList(argList);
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
}
