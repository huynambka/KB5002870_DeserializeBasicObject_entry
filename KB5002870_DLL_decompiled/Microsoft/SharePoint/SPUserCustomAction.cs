using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using System.Xml.Schema;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Newtonsoft.Json;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "UserCustomAction", ServerTypeId = "{232F8709-5DFD-44cf-A35B-7D8538C9336E}", FactoryType = typeof(SPObjectFactory), ObjectUrlPathPropertyName = "ObjectUrlPath", EntityKeyPropertyNames = "Id", PatchUpdateMethodClientName = "Update", PutUpdateMethodClientName = "Update", DeleteMethodClientName = "DeleteObject", ObjectIdentityPropertyName = "CanonicalId", SampleUrl = "{apiroot}/web/UserCustomActions({usercustomactionid})")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPUserCustomAction
{
	internal const string SiteScopeName = "Site";

	internal const string WebScopeName = "Web";

	internal const string ListScopeName = "List";

	private const string AppendTitleResource = "_Title";

	private const string AppendDescriptionResource = "_Description";

	private const string AppendCommandUIExtensionResource = "_CUIExtension";

	internal const string ScriptLinkLocation = "ScriptLink";

	internal const string ClientSideExtensionLocation = "ClientSideExtension.";

	internal const string ClientSideExtensionApplicationLocation = "ClientSideExtension.ApplicationCustomizer";

	internal const string ClientSideExtensionListViewCommandSetLocation = "ClientSideExtension.ListViewCommandSet";

	internal const string ClientSideExtensionListViewCommandSetContextMenuLocation = "ClientSideExtension.ListViewCommandSet.ContextMenu";

	internal const string ClientSideExtensionListViewCommandSetCommandBarLocation = "ClientSideExtension.ListViewCommandSet.CommandBar";

	internal SPUserResource actionTitleResource;

	internal SPUserResource actionDescriptionResource;

	internal SPUserResource actionCommandUIExtensionResource;

	internal string titleResourceKey;

	internal string descriptionResourceKey;

	internal string commandUIExtensionResourceKey;

	internal SPSite actionSite;

	internal SPWeb actionWeb;

	internal Guid actionScopeId = Guid.Empty;

	internal Guid actionFeatureId = Guid.Empty;

	internal Guid appInstanceId = Guid.Empty;

	internal Guid? solutionWebId;

	internal Guid? solutionId;

	internal SPSolutionLevel solutionLevel = SPSolutionLevel.Active;

	internal SPUserCustomActionScope actionScope;

	internal string actionName;

	internal string actionTitle;

	internal string actionDescription;

	internal SPBasePermissions actionRights;

	internal string actionImageUrl;

	internal SPUserCustomActionRegistrationType actionRegistrationType;

	internal string actionRegistrationId;

	internal string actionUrl;

	internal string actionGroup;

	internal string actionLocation;

	internal string clientSideComponentId;

	internal string clientSideComponentProperties;

	internal string actionScriptSrc;

	internal string actionScriptBlock;

	internal int actionSequence;

	internal string actionCommandUIXml;

	internal SPUserCustomActionCollection actionParent;

	internal string versionOfAction;

	internal bool saved;

	internal Guid actionId = Guid.Empty;

	private SPCustomActionElement currentCustomActionElement;

	private string defaultWebLanguageXmlProperties;

	private bool hostWebDialog;

	private string hostWebDialogWidth = "null";

	private string hostWebDialogHeight = "null";

	public Version VersionOfUserCustomAction => SPUtility.CanonicalizeVersion(versionOfAction);

	[ClientCallableProperty]
	public string Name
	{
		get
		{
			return actionName;
		}
		set
		{
			actionName = value;
		}
	}

	[ClientCallableProperty]
	public string Title
	{
		get
		{
			if (actionWeb == null || CultureInfo.CurrentUICulture.LCID == Web.UICulture.LCID)
			{
				return actionTitle;
			}
			return TitleResource.Value;
		}
		set
		{
			TitleResource.Value = value;
			if (CultureInfo.CurrentUICulture.LCID == Web.UICulture.LCID)
			{
				actionTitle = value;
			}
			if (string.IsNullOrEmpty(actionTitle))
			{
				actionTitle = value;
			}
		}
	}

	[ClientCallable]
	public virtual SPUserResource TitleResource
	{
		get
		{
			if (string.IsNullOrEmpty(titleResourceKey))
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(963803246u, ULSCat.msoulscat_WSS_General, "titleResourceKey", typeof(ArgumentException));
			}
			if (actionTitleResource == null)
			{
				if (CultureInfo.CurrentUICulture.LCID != Web.UICulture.LCID)
				{
					actionTitleResource = Web.UserResources[titleResourceKey];
				}
				if (actionTitleResource == null)
				{
					actionTitleResource = new SPUserResource(titleResourceKey, actionTitle, SPResourceType.SingleLine, Web);
				}
				actionTitleResource.Class = SPResourceCategory.UserCustomActionTitle;
			}
			return actionTitleResource;
		}
	}

	[ClientCallableProperty]
	public string Description
	{
		get
		{
			if (CultureInfo.CurrentUICulture.LCID == Web.UICulture.LCID)
			{
				return actionDescription;
			}
			return DescriptionResource.Value;
		}
		set
		{
			DescriptionResource.Value = value;
			if (CultureInfo.CurrentUICulture.LCID == Web.UICulture.LCID)
			{
				actionDescription = value;
			}
			if (string.IsNullOrEmpty(actionDescription))
			{
				actionDescription = value;
			}
		}
	}

	[ClientCallable]
	public virtual SPUserResource DescriptionResource
	{
		get
		{
			if (string.IsNullOrEmpty(descriptionResourceKey))
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(963803247u, ULSCat.msoulscat_WSS_General, "descriptionResourceKey", typeof(ArgumentException));
			}
			if (actionDescriptionResource == null)
			{
				if (CultureInfo.CurrentUICulture.LCID != Web.UICulture.LCID)
				{
					actionDescriptionResource = Web.UserResources[descriptionResourceKey];
				}
				if (actionDescriptionResource == null)
				{
					actionDescriptionResource = new SPUserResource(descriptionResourceKey, actionDescription, SPResourceType.MultiLine, Web);
				}
				actionDescriptionResource.Class = SPResourceCategory.UserCustomActionDescription;
			}
			return actionDescriptionResource;
		}
	}

	[ClientCallableProperty]
	public SPUserCustomActionScope Scope => actionScope;

	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxValue, Value = 65536)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.MinValue, Value = 0)]
	[ClientCallableProperty]
	public int Sequence
	{
		get
		{
			return actionSequence;
		}
		set
		{
			if (!IsValidSequence(value))
			{
				SPUtility.ThrowSPExceptionWithTraceTag(892566067u, ULSCat.msoulscat_WSS_General, "ValueRangeValidationError", "0", 65536.ToString(CultureInfo.InvariantCulture));
			}
			actionSequence = value;
		}
	}

	[ClientCallableProperty]
	public Guid Id
	{
		get
		{
			if (actionId.Equals(Guid.Empty))
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(963803248u, ULSCat.msoulscat_WSS_General, "actionId", typeof(ArgumentException));
			}
			return actionId;
		}
	}

	[ClientCallableConstraint(FixedId = "validUrl", Type = ClientCallableConstraintType.Custom, Value = "MUST be NULL or a server-relative URL or an absolute URL.")]
	[ClientCallableProperty]
	public virtual string ImageUrl
	{
		get
		{
			return actionImageUrl;
		}
		set
		{
			actionImageUrl = value;
		}
	}

	[ClientCallableProperty]
	public virtual SPUserCustomActionRegistrationType RegistrationType
	{
		get
		{
			return actionRegistrationType;
		}
		set
		{
			actionRegistrationType = value;
		}
	}

	[ClientCallableProperty]
	public virtual string RegistrationId
	{
		get
		{
			return actionRegistrationId;
		}
		set
		{
			actionRegistrationId = value;
		}
	}

	[ClientCallableConstraint(FixedId = "validUrlorNull", Type = ClientCallableConstraintType.Custom, Value = "It MUST be NULL or a server-relative url.")]
	[ClientCallableProperty]
	public virtual string Url
	{
		get
		{
			return actionUrl;
		}
		set
		{
			actionUrl = value;
		}
	}

	[ClientCallableProperty]
	public virtual string Location
	{
		get
		{
			return actionLocation;
		}
		set
		{
			actionLocation = value;
		}
	}

	[ClientCallableProperty(IsBeta = true)]
	public virtual Guid ClientSideComponentId
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(clientSideComponentId))
			{
				if (Guid.TryParse(clientSideComponentId, out var result))
				{
					return result;
				}
				ULS.SendTraceTag(21607906u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to Get SPUserCustomAction.ClientSideComponentId for user custom action {0}, id '{1} at web {2}', it has invalid value as Guid.", Title, Id.ToString(), Web.Url);
			}
			return Guid.Empty;
		}
		set
		{
			try
			{
				clientSideComponentId = value.ToString();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(21607907u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to Set SPUserCustomAction.ClientSideComponentId for user custom action {0}, id '{1}' at web {2}, exception: {3}", Title, Id.ToString(), Web.Url, ex);
				throw;
			}
		}
	}

	[ClientCallableProperty(IsBeta = true)]
	public virtual string ClientSideComponentProperties
	{
		get
		{
			return clientSideComponentProperties ?? "";
		}
		set
		{
			clientSideComponentProperties = value ?? "";
		}
	}

	[ClientCallableConstraint(FixedId = "validUrl", Type = ClientCallableConstraintType.Custom, Value = "It MUST be a server-relative url.")]
	[ClientCallableProperty]
	public virtual string ScriptSrc
	{
		get
		{
			return actionScriptSrc;
		}
		set
		{
			actionScriptSrc = value;
		}
	}

	[ClientCallableProperty]
	public virtual string ScriptBlock
	{
		get
		{
			return actionScriptBlock;
		}
		set
		{
			actionScriptBlock = value;
		}
	}

	[ClientCallableProperty]
	public virtual string Group
	{
		get
		{
			return actionGroup;
		}
		set
		{
			actionGroup = value;
		}
	}

	public virtual SPBasePermissions Rights
	{
		get
		{
			return actionRights;
		}
		set
		{
			actionRights = value;
		}
	}

	[ClientCallableConstraint(FixedId = "validXML", Type = ClientCallableConstraintType.Custom, Value = "It MUST be a valid XML document.")]
	[ClientCallableProperty]
	public string CommandUIExtension
	{
		get
		{
			if (CultureInfo.CurrentUICulture.LCID == Web.UICulture.LCID)
			{
				return actionCommandUIXml;
			}
			return CommandUIExtensionResource.Value;
		}
		set
		{
			XmlDocument xmlDocument = LoadCommandUIXmlFromString(value);
			if (xmlDocument == null)
			{
				actionCommandUIXml = null;
				return;
			}
			CommandUIExtensionResource.Value = xmlDocument.OuterXml;
			if (CultureInfo.CurrentUICulture.LCID == Web.UICulture.LCID)
			{
				actionCommandUIXml = value;
			}
			if (string.IsNullOrEmpty(actionCommandUIXml))
			{
				actionCommandUIXml = value;
			}
		}
	}

	public virtual SPUserResource CommandUIExtensionResource
	{
		get
		{
			if (string.IsNullOrEmpty(commandUIExtensionResourceKey))
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1652109928u, ULSCat.msoulscat_WSS_General, "commandUIExtensionResourceKey", typeof(ArgumentException));
			}
			if (actionCommandUIExtensionResource == null)
			{
				if (CultureInfo.CurrentUICulture.LCID != Web.UICulture.LCID)
				{
					actionCommandUIExtensionResource = Web.UserResources[commandUIExtensionResourceKey];
				}
				if (actionCommandUIExtensionResource == null)
				{
					actionCommandUIExtensionResource = new SPUserResource(commandUIExtensionResourceKey, actionCommandUIXml, SPResourceType.MultiLine, Web);
				}
				actionCommandUIExtensionResource.Class = SPResourceCategory.UserCustomActionCommandUIExtension;
			}
			return actionCommandUIExtensionResource;
		}
	}

	internal Guid FeatureId
	{
		set
		{
			actionFeatureId = value;
		}
	}

	internal Guid AppInstanceId
	{
		set
		{
			appInstanceId = value;
		}
	}

	internal Guid? SolutionWebId
	{
		get
		{
			return solutionWebId;
		}
		set
		{
			solutionWebId = value;
		}
	}

	internal Guid? SolutionId
	{
		set
		{
			solutionId = value;
		}
	}

	internal SPSolutionLevel SolutionLevel
	{
		set
		{
			solutionLevel = value;
		}
	}

	[ClientCallable(Name = "VersionOfUserCustomAction")]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	internal string VersionOfUserCustomAction_Client => VersionOfUserCustomAction.ToString();

	[ClientCallable(Name = "Rights")]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	internal SPBasePermissions_Client Rights_Client
	{
		get
		{
			return new SPBasePermissions_Client(actionRights);
		}
		set
		{
			actionRights = value.BasePermissions;
		}
	}

	internal virtual Uri ObjectUrlPath
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	internal virtual string CanonicalId
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	internal Guid SiteId
	{
		get
		{
			if (actionSite == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(892566068u, ULSCat.msoulscat_WSS_General, "actionSite", typeof(ArgumentException));
			}
			return actionSite.ID;
		}
	}

	internal Guid WebId
	{
		get
		{
			if (actionWeb == null)
			{
				if (SPUserCustomActionScope.Site != actionScope)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(963803249u, ULSCat.msoulscat_WSS_General, "actionScope", typeof(ArgumentException));
				}
				if (actionSite == null)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(963803250u, ULSCat.msoulscat_WSS_General, "actionSite", typeof(ArgumentException));
				}
				return Guid.Empty;
			}
			return actionWeb.ID;
		}
	}

	internal bool IsSavedYet => saved;

	internal SPSite Site
	{
		get
		{
			if (actionSite == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(963803251u, ULSCat.msoulscat_WSS_General, "actionSite", typeof(ArgumentException));
			}
			return actionSite;
		}
	}

	internal SPWeb Web
	{
		get
		{
			if (actionWeb == null)
			{
				if (SPUserCustomActionScope.Site != actionScope)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(963803252u, ULSCat.msoulscat_WSS_General, "actionScope", typeof(ArgumentException));
				}
				if (actionSite == null)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(963803253u, ULSCat.msoulscat_WSS_General, "actionSite", typeof(ArgumentException));
				}
				return actionSite.RootWeb;
			}
			return actionWeb;
		}
	}

	internal bool IsClientSide
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(Location))
			{
				return Location.StartsWith("ClientSideExtension.", StringComparison.OrdinalIgnoreCase);
			}
			return false;
		}
	}

	internal SPUserCustomAction()
	{
	}

	[ClientCallableExceptionConstraint(Condition = "Save Conflict. Your changes conflict with those made concurrently by another user. If you want your changes to be applied, click Back in your Web browser, refresh the page, and resubmit your changes.", ErrorType = typeof(SPException), FixedId = "saveconflict", ErrorCode = -2130575305)]
	[ClientCallableMethod(ReturnThisObjectState = true)]
	public virtual void Update()
	{
		if (!IsClientSide)
		{
			CheckACPPermissionsForCurrentUser();
		}
		ValidateClientSideAction();
		string text = null;
		int num = 0;
		if (string.Compare(Location, "ScriptLink", StringComparison.OrdinalIgnoreCase) == 0 && (!string.IsNullOrEmpty(RegistrationId) || RegistrationType != SPUserCustomActionRegistrationType.None || !string.IsNullOrEmpty(CommandUIExtension) || !string.IsNullOrEmpty(RegistrationId)))
		{
			SPUtility.ThrowSPExceptionWithTraceTag(1714974058u, ULSCat.msoulscat_WSS_General, "InvalidCustomActionUseOfScriptLink");
		}
		currentCustomActionElement = null;
		defaultWebLanguageXmlProperties = null;
		text = Validate();
		Version version = SPUtility.CanonicalizeVersion(versionOfAction);
		int build = 0;
		if (int.MaxValue != version.Build)
		{
			build = version.Build + 1;
		}
		Version version2 = new Version(version.Major, version.Minor, build, version.Revision);
		versionOfAction = SPUtility.CanonicalizeVersion(version2).ToString();
		SqlSession sqlSession = actionSite.SqlSession;
		using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_AddOrUpdateCustomAction(actionId, actionScopeId, SiteId, WebId, actionFeatureId, solutionId, solutionWebId, (int)solutionLevel, (int)actionScope, text, versionOfAction))
		{
			sqlSession.ExecuteNonQuery(sPSqlCommand);
			num = sPSqlCommand.ReturnValue;
		}
		if (num != 0)
		{
			if (212 == num)
			{
				SPUtility.ThrowSPExceptionWithTraceTag(943011681u, ULSCat.msoulscat_WSS_General, "SPUserCustomActionFailedToSaveSiteCollectionLocked", actionId.ToString("B"));
			}
			else if (1816 == num)
			{
				SPUtility.ThrowSPExceptionWithTraceTag(943011682u, ULSCat.msoulscat_WSS_General, "SPUserCustomActionFailedToSaveSiteCollectionQuota", actionId.ToString("B"));
			}
			else
			{
				SPUtility.ThrowSPExceptionWithTraceTag(892566069u, ULSCat.msoulscat_WSS_General, "SPUserCustomActionFailedToSave", actionId.ToString("B"), num);
			}
		}
		if (actionTitleResource != null)
		{
			actionTitleResource.UpdateInternal();
		}
		if (actionDescriptionResource != null)
		{
			actionDescriptionResource.UpdateInternal();
		}
		if (actionCommandUIExtensionResource != null)
		{
			actionCommandUIExtensionResource.UpdateInternal();
		}
		saved = true;
		ULS.SendTraceTag(20301218u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "UserCustomAction updated. Id: {0}. ScopeId: {1}. ScopeType: {2}. Feature: {3}. Solution: {4}. SolutionWeb: {5}. SolutionLevel: {6}.", actionId, actionScopeId, actionScope, actionFeatureId, solutionId, solutionWebId, solutionLevel);
	}

	[ClientCallableExceptionConstraint(Condition = "Save Conflict. Your changes conflict with those made concurrently by another user. If you want your changes to be applied, click Back in your Web browser, refresh the page, and resubmit your changes.", ErrorType = typeof(SPException), FixedId = "saveconflict", ErrorCode = -2130575305)]
	[ClientCallableMethod(Name = "DeleteObject", RemoveThisObjectFromParentCollection = true)]
	public virtual void Delete()
	{
		int scopeRecordsRemaining = 0;
		int parentScopeRecordsRemaining = 0;
		Delete(out scopeRecordsRemaining, out parentScopeRecordsRemaining);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
	protected virtual string Validate()
	{
		string text = null;
		if (actionSite == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(892566070u, ULSCat.msoulscat_WSS_General, "site", typeof(ArgumentException));
		}
		if (actionScopeId.Equals(Guid.Empty))
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(892566071u, ULSCat.msoulscat_WSS_General, "scopeId", typeof(ArgumentException));
		}
		if (actionId.Equals(Guid.Empty))
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(892566113u, ULSCat.msoulscat_WSS_General, "id", typeof(ArgumentException));
		}
		if (SPUserCustomActionScope.List != actionScope && SPUserCustomActionScope.Web != actionScope && SPUserCustomActionScope.Site != actionScope)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(892566114u, ULSCat.msoulscat_WSS_General, "scope", typeof(ArgumentException));
		}
		if (string.IsNullOrEmpty(actionLocation))
		{
			SPUtility.ThrowSPExceptionWithTraceTag(892566116u, ULSCat.msoulscat_WSS_General, "PropertyRequired", "Location");
		}
		if (!string.IsNullOrEmpty(ScriptSrc) && string.Compare(actionLocation, "ScriptLink", StringComparison.Ordinal) != 0)
		{
			SPUtility.ThrowSPExceptionWithTraceTag(1633955938u, ULSCat.msoulscat_WSS_General, "InvalidCustomActionScriptUsage", "ScriptSrc", "ScriptLink");
		}
		if (!string.IsNullOrEmpty(ScriptBlock) && string.Compare(actionLocation, "ScriptLink", StringComparison.Ordinal) != 0)
		{
			SPUtility.ThrowSPExceptionWithTraceTag(1633955939u, ULSCat.msoulscat_WSS_General, "InvalidCustomActionScriptUsage", "ScriptBlock", "ScriptLink");
		}
		if (string.IsNullOrEmpty(versionOfAction))
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(892566117u, ULSCat.msoulscat_WSS_General, "versionOfAction", typeof(ArgumentException));
		}
		text = SerializePropertiesToXml(Web.UICulture);
		ValidateSerializedXmlProperties(text);
		return text;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMemberOutParam)]
	protected void Delete(out int scopeRecordsRemaining, out int parentScopeRecordsRemaining)
	{
		if (actionSite == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(892566118u, ULSCat.msoulscat_WSS_General, "site", typeof(ArgumentException));
		}
		if (actionParent == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(892566119u, ULSCat.msoulscat_WSS_General, "parent", typeof(ArgumentException));
		}
		scopeRecordsRemaining = -1;
		parentScopeRecordsRemaining = -1;
		if (saved)
		{
			SqlSession sqlSession = actionSite.SqlSession;
			bool flag = false;
			using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_DeleteCustomAction(actionId, actionScopeId, SiteId, WebId, (int)solutionLevel, Web.ID, (int)actionScope))
			{
				using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sPSqlCommand))
				{
					while (sqlDataReader.Read())
					{
						if (2 != sqlDataReader.FieldCount)
						{
							sqlDataReader.NextResult();
							continue;
						}
						if (flag)
						{
							ULS.SendTraceTag(892566120u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "The remaining book keeping variables have already been set after deleting a SPUserCustomAction");
							SPUtility.ThrowSPExceptionWithTraceTag(892566122u, ULSCat.msoulscat_WSS_General, "SPUserCustomActionFailedToPostProcessDelete", actionId.ToString("B"));
						}
						if (!sqlDataReader.HasRows)
						{
							ULS.SendTraceTag(892566123u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "The row indicating the remaining records was not returned after deleting a SPUserCustomAction");
							SPUtility.ThrowSPExceptionWithTraceTag(892566125u, ULSCat.msoulscat_WSS_General, "SPUserCustomActionFailedToPostProcessDelete", actionId.ToString("B"));
						}
						if (string.Compare(sqlDataReader.GetName(0), "ScopeCount", ignoreCase: true, CultureInfo.InvariantCulture) != 0)
						{
							ULS.SendTraceTag(892566130u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "The ScopeCount column was not found after deleting a SPUserCustomAction");
							SPUtility.ThrowSPExceptionWithTraceTag(892612713u, ULSCat.msoulscat_WSS_General, "SPUserCustomActionFailedToPostProcessDelete", actionId.ToString("B"));
						}
						if (string.Compare(sqlDataReader.GetName(1), "ParentScopeCount", ignoreCase: true, CultureInfo.InvariantCulture) != 0)
						{
							ULS.SendTraceTag(892612717u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "The ParentScopeCount column was not found after deleting a SPUserCustomAction");
							SPUtility.ThrowSPExceptionWithTraceTag(892612718u, ULSCat.msoulscat_WSS_General, "SPUserCustomActionFailedToPostProcessDelete", actionId.ToString("B"));
						}
						scopeRecordsRemaining = (int)sqlDataReader[0];
						parentScopeRecordsRemaining = (int)sqlDataReader[1];
						flag = true;
					}
				}
				if (sPSqlCommand.ReturnValue != 0)
				{
					SPUtility.ThrowSPExceptionWithTraceTag(892612726u, ULSCat.msoulscat_WSS_General, "SPUserCustomActionFailedToDelete", actionId.ToString("B"), sPSqlCommand.ReturnValue);
				}
			}
			saved = false;
		}
		actionParent.Dirty = true;
	}

	internal void CopyFrom(SPUserCustomAction toCopy)
	{
		if (toCopy == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1647603057u, ULSCat.msoulscat_WSS_General, "toCopy", typeof(ArgumentException));
		}
		actionDescription = toCopy.actionDescription;
		actionTitle = toCopy.actionTitle;
		actionGroup = toCopy.actionGroup;
		actionImageUrl = toCopy.actionImageUrl;
		actionLocation = toCopy.actionLocation;
		actionScriptSrc = toCopy.actionScriptSrc;
		actionScriptBlock = toCopy.actionScriptBlock;
		actionRegistrationType = toCopy.actionRegistrationType;
		actionRegistrationId = toCopy.actionRegistrationId;
		actionName = toCopy.actionName;
		actionSequence = toCopy.actionSequence;
		actionUrl = toCopy.actionUrl;
		clientSideComponentId = toCopy.clientSideComponentId;
		clientSideComponentProperties = toCopy.clientSideComponentProperties;
		actionRights = toCopy.actionRights;
		actionCommandUIXml = toCopy.actionCommandUIXml;
	}

	internal void InitializeNew(Guid scopeId, SPSite site, SPWeb web, SPUserCustomActionScope scope, SPUserCustomActionCollection parent)
	{
		if (site == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(892612729u, ULSCat.msoulscat_WSS_General, "site", typeof(ArgumentException));
		}
		if (parent == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(892612730u, ULSCat.msoulscat_WSS_General, "parent", typeof(ArgumentException));
		}
		if (SPUserCustomActionScope.List != scope && SPUserCustomActionScope.Site != scope && SPUserCustomActionScope.Web != scope)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(892612961u, ULSCat.msoulscat_WSS_General, "scope", typeof(ArgumentException));
		}
		actionSite = site;
		actionWeb = web;
		actionId = Guid.NewGuid();
		titleResourceKey = BuildResourceKey("_Title");
		descriptionResourceKey = BuildResourceKey("_Description");
		commandUIExtensionResourceKey = BuildResourceKey("_CUIExtension");
		actionScopeId = scopeId;
		actionScope = scope;
		actionParent = parent;
		saved = false;
		versionOfAction = SPUtility.CanonicalizeVersion(Assembly.GetExecutingAssembly().GetName().Version).ToString();
		actionRights = SPBasePermissions.EmptyMask;
	}

	internal void InitializeFromMarkup(Guid id, Guid scopeId, SPSite site, SPWeb web, SPUserCustomActionScope scope, string xmlProperties, bool markupIsFromDataBase, string version, SPUserCustomActionCollection parent, Guid initialSolutionWebId)
	{
		if (site == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(892612962u, ULSCat.msoulscat_WSS_General, "site", typeof(ArgumentException));
		}
		if (id.Equals(Guid.Empty))
		{
			SPUtility.ThrowSPExceptionWithTraceTag(892612963u, ULSCat.msoulscat_WSS_General, "InvalidCustomActionPropertyType", "Id", string.Empty, typeof(Guid).ToString());
		}
		if (scopeId.Equals(Guid.Empty))
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1681290593u, ULSCat.msoulscat_WSS_General, "scopeId", typeof(ArgumentException));
		}
		if (parent == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(892612970u, ULSCat.msoulscat_WSS_General, "parent", typeof(ArgumentException));
		}
		if (string.IsNullOrEmpty(version))
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1681290594u, ULSCat.msoulscat_WSS_General, "version", typeof(ArgumentException));
		}
		actionSite = site;
		actionWeb = web;
		actionId = id;
		titleResourceKey = BuildResourceKey("_Title");
		actionScopeId = scopeId;
		actionScope = scope;
		descriptionResourceKey = BuildResourceKey("_Description");
		actionParent = parent;
		versionOfAction = version;
		commandUIExtensionResourceKey = BuildResourceKey("_CUIExtension");
		DeserializePropertiesFromXml(xmlProperties);
		saved = markupIsFromDataBase;
		solutionWebId = initialSolutionWebId;
	}

	internal SPCustomActionElement CreateSPCustomActionElementFromSPUserCustomAction(CultureInfo culture)
	{
		if (currentCustomActionElement != null)
		{
			return currentCustomActionElement;
		}
		XmlDocument xmlDocumentRetrieved = null;
		SPCustomActionElement sPCustomActionElement = null;
		string text = string.Concat(actionId, "|", versionOfAction, "|", culture.ToString());
		SPXmlDocCache.TryGetValue(text, out xmlDocumentRetrieved);
		if (xmlDocumentRetrieved == null)
		{
			int num = 0;
			xmlDocumentRetrieved = new XmlDocument();
			if (!string.IsNullOrEmpty(defaultWebLanguageXmlProperties) && (CultureInfo.InvariantCulture == culture || culture.LCID == Web.UICulture.LCID))
			{
				num = defaultWebLanguageXmlProperties.Length;
				using XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(defaultWebLanguageXmlProperties));
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocumentRetrieved.Load(xmlTextReader);
			}
			else
			{
				string text2 = SerializePropertiesToXml(culture);
				num = text2.Length;
				using XmlTextReader xmlTextReader2 = new XmlTextReader(new StringReader(text2));
				xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocumentRetrieved.Load(xmlTextReader2);
			}
			num = (num + text.Length) * 2;
			SPXmlDocCache.Add(text, xmlDocumentRetrieved, overwriteIfExists: true, doesExpire: true, num);
		}
		sPCustomActionElement = new SPCustomActionElement();
		sPCustomActionElement.XmlDefinition = xmlDocumentRetrieved.DocumentElement.ChildNodes[0];
		currentCustomActionElement = sPCustomActionElement;
		return currentCustomActionElement;
	}

	private XmlDocument LoadCommandUIXmlFromString(string commandUI)
	{
		XmlDocument xmlDocument = null;
		if (!string.IsNullOrEmpty(commandUI))
		{
			StringReader stringReader = null;
			XmlTextReader xmlTextReader = null;
			XmlNode xmlNode = null;
			XmlNodeType xmlNodeType = XmlNodeType.None;
			stringReader = new StringReader(commandUI);
			xmlTextReader = new XmlTextReader(stringReader);
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument = new XmlDocument();
			xmlNodeType = xmlTextReader.MoveToContent();
			if (xmlNodeType != XmlNodeType.Element)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(896101432u, ULSCat.msoulscat_WSS_General, null, typeof(ArgumentException), "RequiredXmlRootElementNotFound", "CommandUIExtension");
			}
			xmlNode = xmlDocument.ReadNode(xmlTextReader);
			if (xmlNode == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(896101433u, ULSCat.msoulscat_WSS_General, null, typeof(ArgumentException), "RequiredXmlRootElementNotFound", "CommandUIExtension");
			}
			if (string.Compare("CommandUIExtension", xmlNode.Name, StringComparison.OrdinalIgnoreCase) != 0)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(896101473u, ULSCat.msoulscat_WSS_General, null, typeof(ArgumentException), "RequiredXmlRootTagMismatchFromXmlData", xmlNode.Name, "CommandUIExtension", "CommandUIExtension");
			}
			xmlDocument.AppendChild(xmlNode);
		}
		return xmlDocument;
	}

	internal string SerializePropertiesToXml(CultureInfo culture)
	{
		string text = null;
		using MemoryStream memoryStream = new MemoryStream();
		using StreamWriter output = new StreamWriter(memoryStream, Encoding.Unicode);
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.Encoding = Encoding.Unicode;
		using (ScopedXmlWriter scopedXmlWriter = new ScopedXmlWriter(XmlWriter.Create(output, xmlWriterSettings), null))
		{
			using (new ScopedXmlWriterElement(scopedXmlWriter.Value, string.Empty, "Elements", "http://schemas.microsoft.com/sharepoint/"))
			{
				WritePropertiesToXml(scopedXmlWriter.Value, culture, null);
			}
		}
		using StreamReader streamReader = new StreamReader(memoryStream, Encoding.Unicode);
		memoryStream.Position = 0L;
		return streamReader.ReadToEnd();
	}

	internal void WritePropertiesToXml(XmlWriter writer, CultureInfo culture, bool? isRootWebOnly)
	{
		writer.WriteStartElement("CustomAction");
		string text = null;
		string text2 = null;
		string text3 = null;
		if (CultureInfo.InvariantCulture == culture || culture.LCID == Web.UICulture.LCID)
		{
			text = actionDescription;
			text2 = actionTitle;
			text3 = actionCommandUIXml;
		}
		else
		{
			text = DescriptionResource.GetValueForUICulture(culture);
			text2 = TitleResource.GetValueForUICulture(culture);
			text3 = CommandUIExtensionResource.GetValueForUICulture(culture);
			if (string.IsNullOrEmpty(text))
			{
				text = actionDescription;
			}
			if (string.IsNullOrEmpty(text2))
			{
				text2 = actionTitle;
			}
			if (string.IsNullOrEmpty(text3))
			{
				text3 = actionCommandUIXml;
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			writer.WriteAttributeString("Description", text);
		}
		if (!string.IsNullOrEmpty(text2))
		{
			writer.WriteAttributeString("Title", text2);
		}
		if (!string.IsNullOrEmpty(actionGroup))
		{
			writer.WriteAttributeString("GroupId", actionGroup);
		}
		if (!string.IsNullOrEmpty(actionName))
		{
			writer.WriteAttributeString("Id", actionName);
		}
		else
		{
			writer.WriteAttributeString("Id", actionId.ToString("B"));
		}
		if (!string.IsNullOrEmpty(actionImageUrl))
		{
			writer.WriteAttributeString("ImageUrl", actionImageUrl);
		}
		writer.WriteAttributeString("Location", actionLocation);
		if (!string.IsNullOrEmpty(actionScriptSrc))
		{
			writer.WriteAttributeString("ScriptSrc", actionScriptSrc);
		}
		if (!string.IsNullOrEmpty(actionScriptBlock))
		{
			writer.WriteAttributeString("ScriptBlock", actionScriptBlock);
		}
		if (!string.IsNullOrEmpty(actionRegistrationId))
		{
			writer.WriteAttributeString("RegistrationId", actionRegistrationId);
		}
		if (!string.IsNullOrEmpty(clientSideComponentId))
		{
			writer.WriteAttributeString("ClientSideComponentId", clientSideComponentId);
		}
		if (!string.IsNullOrEmpty(clientSideComponentProperties))
		{
			writer.WriteAttributeString("ClientSideComponentProperties", clientSideComponentProperties);
		}
		if (actionRegistrationType != SPUserCustomActionRegistrationType.None)
		{
			writer.WriteAttributeString("RegistrationType", actionRegistrationType.ToString());
		}
		if (SPBasePermissions.EmptyMask != actionRights)
		{
			writer.WriteAttributeString("Rights", actionRights.ToString());
		}
		writer.WriteAttributeString("Sequence", actionSequence.ToString(CultureInfo.InvariantCulture));
		if (isRootWebOnly.HasValue && isRootWebOnly.Value)
		{
			writer.WriteAttributeString("RootWebOnly", "TRUE");
		}
		string useThisCommandUIExtensionNew = string.Empty;
		SPUserCustomActionFormatter.FixAppCustomActionIfNeeded(text3, out useThisCommandUIExtensionNew, appInstanceId, Web, hostWebDialog, hostWebDialogWidth, hostWebDialogHeight, actionTitle, actionUrl, out var fixedActionUrl);
		actionUrl = fixedActionUrl;
		if (!string.IsNullOrEmpty(actionUrl))
		{
			writer.WriteStartElement("UrlAction");
			writer.WriteAttributeString("Url", actionUrl);
			writer.WriteEndElement();
		}
		if (!string.IsNullOrEmpty(text3))
		{
			writer.WriteRaw(useThisCommandUIExtensionNew);
		}
		writer.WriteEndElement();
	}

	internal void DeserializePropertiesFromXml(string xmlProperties)
	{
		bool flag = false;
		if (string.IsNullOrEmpty(xmlProperties))
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(892612965u, ULSCat.msoulscat_WSS_General, "xmlProperties", typeof(ArgumentException));
		}
		using (StringReader input = new StringReader(xmlProperties))
		{
			using XmlReader xmlReader = XmlReader.Create(input);
			while (xmlReader.Read())
			{
				if (xmlReader.IsStartElement("CustomAction"))
				{
					actionDescription = xmlReader.GetAttribute("Description");
					actionTitle = xmlReader.GetAttribute("Title");
					actionGroup = xmlReader.GetAttribute("GroupId");
					actionImageUrl = xmlReader.GetAttribute("ImageUrl");
					actionLocation = xmlReader.GetAttribute("Location");
					actionScriptSrc = xmlReader.GetAttribute("ScriptSrc");
					actionScriptBlock = xmlReader.GetAttribute("ScriptBlock");
					actionRegistrationId = xmlReader.GetAttribute("RegistrationId");
					actionName = xmlReader.GetAttribute("Id");
					clientSideComponentId = xmlReader.GetAttribute("ClientSideComponentId");
					clientSideComponentProperties = xmlReader.GetAttribute("ClientSideComponentProperties");
					string attribute = xmlReader.GetAttribute("HostWebDialog");
					if (!string.IsNullOrEmpty(attribute) && bool.TryParse(attribute, out hostWebDialog) && hostWebDialog)
					{
						hostWebDialogWidth = xmlReader.GetAttribute("HostWebDialogWidth");
						hostWebDialogHeight = xmlReader.GetAttribute("HostWebDialogHeight");
						int result;
						if (string.IsNullOrEmpty(hostWebDialogWidth))
						{
							hostWebDialogWidth = "null";
						}
						else if (!int.TryParse(hostWebDialogWidth, NumberStyles.Integer, NumberFormatInfo.InvariantInfo, out result))
						{
							throw new SPException(SPResource.GetString("DialogWidthIsNotValid"));
						}
						if (string.IsNullOrEmpty(hostWebDialogHeight))
						{
							hostWebDialogHeight = "null";
						}
						else if (!int.TryParse(hostWebDialogHeight, NumberStyles.Integer, NumberFormatInfo.InvariantInfo, out result))
						{
							throw new SPException(SPResource.GetString("DialogHeightIsNotValid"));
						}
					}
					string attribute2 = xmlReader.GetAttribute("Sequence");
					int result2 = 0;
					if (int.TryParse(attribute2, NumberStyles.Integer, NumberFormatInfo.InvariantInfo, out result2))
					{
						if (!IsValidSequence(result2))
						{
							actionSequence = 65536;
						}
						else
						{
							actionSequence = result2;
						}
					}
					else
					{
						actionSequence = 65536;
					}
					string attribute3 = xmlReader.GetAttribute("RegistrationType");
					if (string.IsNullOrEmpty(attribute3))
					{
						actionRegistrationType = SPUserCustomActionRegistrationType.None;
					}
					else if (string.Compare(attribute3, SPUserCustomActionRegistrationType.ContentType.ToString(), ignoreCase: true, CultureInfo.InvariantCulture) == 0)
					{
						actionRegistrationType = SPUserCustomActionRegistrationType.ContentType;
					}
					else if (string.Compare(attribute3, SPUserCustomActionRegistrationType.FileType.ToString(), ignoreCase: true, CultureInfo.InvariantCulture) == 0)
					{
						actionRegistrationType = SPUserCustomActionRegistrationType.FileType;
					}
					else if (string.Compare(attribute3, SPUserCustomActionRegistrationType.List.ToString(), ignoreCase: true, CultureInfo.InvariantCulture) == 0)
					{
						actionRegistrationType = SPUserCustomActionRegistrationType.List;
					}
					else if (string.Compare(attribute3, SPUserCustomActionRegistrationType.ProgId.ToString(), ignoreCase: true, CultureInfo.InvariantCulture) == 0)
					{
						actionRegistrationType = SPUserCustomActionRegistrationType.ProgId;
					}
					else
					{
						SPUtility.ThrowSPExceptionWithTraceTag(963803254u, ULSCat.msoulscat_WSS_General, "InvalidCustomActionPropertyType", "RegistrationType", actionId.ToString("B"), typeof(SPUserCustomActionRegistrationType).ToString());
					}
					string attribute4 = xmlReader.GetAttribute("Rights");
					if (string.IsNullOrEmpty(attribute4))
					{
						actionRights = SPBasePermissions.EmptyMask;
					}
					else
					{
						try
						{
							actionRights = (SPBasePermissions)Enum.Parse(typeof(SPBasePermissions), attribute4, ignoreCase: true);
						}
						catch (Exception)
						{
							SPUtility.ThrowSPExceptionWithTraceTag(1681290595u, ULSCat.msoulscat_WSS_General, "InvalidCustomActionPropertyType", "Rights", actionId.ToString("B"), typeof(SPBasePermissions).ToString());
						}
					}
					flag = true;
				}
				else if (xmlReader.IsStartElement("UrlAction"))
				{
					actionUrl = xmlReader.GetAttribute("Url");
				}
				else if (xmlReader.IsStartElement("CommandUIExtension"))
				{
					actionCommandUIXml = xmlReader.ReadOuterXml();
				}
			}
		}
		if (!flag)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(963803256u, ULSCat.msoulscat_WSS_General, null, typeof(ArgumentException), "RequiredCustomActionElementTag", "CustomAction");
		}
		defaultWebLanguageXmlProperties = xmlProperties;
	}

	private void ValidateSerializedXmlProperties(string serializedXmlProperties)
	{
		if (string.IsNullOrEmpty(serializedXmlProperties))
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(892612973u, ULSCat.msoulscat_WSS_General, "serializedXmlProperties", typeof(ArgumentException));
		}
		using StringReader input = new StringReader(serializedXmlProperties);
		XmlTextReader xmlTextReader = new XmlTextReader(input);
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		SPUtility.XsdValidateXml(xmlTextReader, string.Empty, null, "Elements", CustomActionXmlValidationCallBack);
	}

	private void CustomActionXmlValidationCallBack(object sender, ValidationEventArgs evtargs)
	{
		string text = null;
		XmlSchemaException exception = evtargs.Exception;
		text = SPResource.GetString("UserCustomActionFailedXmlValidationWithDetails", evtargs.Message);
		ULS.SendTraceTag(892612974u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, text);
		throw new XmlSchemaException(text, exception);
	}

	private string BuildResourceKey(string toAppend)
	{
		if (actionId.Equals(Guid.Empty))
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(963803257u, ULSCat.msoulscat_WSS_General, "actionId", typeof(ArgumentException));
		}
		return actionId.ToString("B").ToLower() + toAppend;
	}

	internal static SPUserCustomActionScope StringToUserCustomActionScope(string scope)
	{
		if (string.IsNullOrEmpty(scope))
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(892612975u, ULSCat.msoulscat_WSS_General, "scope", typeof(ArgumentException));
		}
		if (string.Compare("Site", scope, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
		{
			return SPUserCustomActionScope.Site;
		}
		if (string.Compare("Web", scope, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
		{
			return SPUserCustomActionScope.Web;
		}
		if (string.Compare("List", scope, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
		{
			return SPUserCustomActionScope.List;
		}
		SPUtility.ThrowArgumentExceptionWithTraceTag(892612976u, ULSCat.msoulscat_WSS_General, "scope", typeof(ArgumentException));
		return SPUserCustomActionScope.Unknown;
	}

	private bool IsValidSequence(int sequence)
	{
		if (0 > sequence || 65536 < sequence)
		{
			return false;
		}
		return true;
	}

	internal virtual void CheckACPPermissionsForCurrentUser()
	{
		switch (Scope)
		{
		case SPUserCustomActionScope.Web:
			if (!Web.DoesUserHavePermissions(SPBasePermissions.AddAndCustomizePages))
			{
				throw new UnauthorizedAccessException();
			}
			break;
		case SPUserCustomActionScope.Site:
			if (!Site.RootWeb.DoesUserHavePermissions(SPBasePermissions.AddAndCustomizePages))
			{
				throw new UnauthorizedAccessException();
			}
			break;
		default:
			throw new UnauthorizedAccessException();
		}
	}

	private void ValidateClientSideAction()
	{
		if (!IsClientSide)
		{
			if (ClientSideComponentId != Guid.Empty || !string.IsNullOrWhiteSpace(ClientSideComponentProperties))
			{
				SPUtility.ThrowSPExceptionWithTraceTag(24240855u, ULSCat.msoulscat_WSS_General, "UnsupportedClientSidePropertyForClassicAction");
			}
			return;
		}
		if (!string.Equals(Location, "ClientSideExtension.ApplicationCustomizer", StringComparison.OrdinalIgnoreCase) && !string.Equals(Location, "ClientSideExtension.ListViewCommandSet", StringComparison.OrdinalIgnoreCase) && !string.Equals(Location, "ClientSideExtension.ListViewCommandSet.ContextMenu", StringComparison.OrdinalIgnoreCase) && !string.Equals(Location, "ClientSideExtension.ListViewCommandSet.CommandBar", StringComparison.OrdinalIgnoreCase))
		{
			SPUtility.ThrowSPExceptionWithTraceTag(24240856u, ULSCat.msoulscat_WSS_General, "InvalidLocationValueForClientSideAction");
		}
		if (RegistrationType != SPUserCustomActionRegistrationType.None && RegistrationType != SPUserCustomActionRegistrationType.List)
		{
			SPUtility.ThrowSPExceptionWithTraceTag(24240857u, ULSCat.msoulscat_WSS_General, "UnsupportedRegistrationTypeForClientSideAction");
		}
		List<string> list = new List<string>();
		if (!string.IsNullOrWhiteSpace(ImageUrl))
		{
			list.Add("ImageUrl");
		}
		if (!string.IsNullOrWhiteSpace(Url))
		{
			list.Add("Url");
		}
		if (!string.IsNullOrWhiteSpace(ScriptSrc))
		{
			list.Add("ScriptSrc");
		}
		if (!string.IsNullOrWhiteSpace(ScriptBlock))
		{
			list.Add("ScriptBlock");
		}
		if (!string.IsNullOrWhiteSpace(Group))
		{
			list.Add("Group");
		}
		if (!string.IsNullOrWhiteSpace(CommandUIExtension))
		{
			list.Add("CommandUIExtension");
		}
		if (list.Count > 0)
		{
			SPUtility.ThrowSPExceptionWithTraceTag(24240858u, ULSCat.msoulscat_WSS_General, "UnsupportedPropertyForClientSideAction", string.Join(",", list.ToArray()));
		}
		if (string.Equals(Location, "ClientSideExtension.ApplicationCustomizer", StringComparison.OrdinalIgnoreCase) && (!string.IsNullOrWhiteSpace(RegistrationId) || RegistrationType != SPUserCustomActionRegistrationType.None))
		{
			SPUtility.ThrowSPExceptionWithTraceTag(24240859u, ULSCat.msoulscat_WSS_General, "InvalidCustomActionUseOfApplicationCustomizer");
		}
		if (string.IsNullOrWhiteSpace(ClientSideComponentProperties))
		{
			return;
		}
		try
		{
			JsonConvert.DeserializeObject(ClientSideComponentProperties);
		}
		catch (Exception ex)
		{
			SPUtility.ThrowSPExceptionWithTraceTag(24240860u, ULSCat.msoulscat_WSS_General, "InvalidJSONPropertyValue", "ClientSideComponentProperties", ex);
		}
	}
}
