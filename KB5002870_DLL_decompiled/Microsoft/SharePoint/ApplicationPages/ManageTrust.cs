using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.Web.CommandUI;

namespace Microsoft.SharePoint.ApplicationPages;

public class ManageTrust : GlobalAdminPageBase, IPostBackEventHandler
{
	[Flags]
	internal enum ManageTrustNavigateOptions
	{
		None = 0,
		UrlTarget = 0,
		SelectionAttributeTarget = 1,
		AppendSelectionIdParameter = 0x10,
		FullPage = 0,
		ModalDialog = 8
	}

	internal enum TrustListItemType
	{
		ServiceFarmTrust = 1,
		RootAuthority
	}

	internal sealed class ManageTrustNavigateCommand : SPRibbonCommand
	{
		internal static string ToClientScript(bool value)
		{
			if (!value)
			{
				return "false";
			}
			return "true";
		}

		public ManageTrustNavigateCommand(string commandId, string[] targetAttributes, ManageTrustNavigateOptions? options, bool alwaysEnabled, bool IsDeleteMethod)
			: base(commandId, (string)null, (string)null)
		{
			if (string.IsNullOrEmpty(commandId))
			{
				throw new ArgumentNullException("commandId");
			}
			if (targetAttributes == null)
			{
				throw new ArgumentNullException("targetAttributes");
			}
			if (IsDeleteMethod && targetAttributes.Length < 2)
			{
				throw new ArgumentException("targetAttributes");
			}
			if (!IsDeleteMethod)
			{
				bool value = 1 == ((uint?)options & 1u);
				bool value2 = 8 == ((uint?)options & 8u);
				((SPRibbonCommand)this).HandlerStatement = string.Format(CultureInfo.InvariantCulture, "SP.UI.Admin.ManageTrustPageComponent.navigate('{0}', {1}, {2})", new object[3]
				{
					SPHttpUtility.EcmaScriptStringLiteralEncode(targetAttributes[0]),
					ToClientScript(value),
					ToClientScript(value2)
				});
			}
			else
			{
				((SPRibbonCommand)this).HandlerStatement = string.Format(CultureInfo.InvariantCulture, "SP.UI.Admin.ManageTrustPageComponent.handleDeleteMethod('{0}', '{1}')", new object[2]
				{
					targetAttributes[0],
					targetAttributes[1]
				});
			}
			if (alwaysEnabled)
			{
				((SPRibbonCommand)this).EnabledStatement = "true";
			}
			else
			{
				((SPRibbonCommand)this).EnabledStatement = "SP.UI.Admin.ManageTrustPageComponent.enabledIfSelected(\"trustType\")";
			}
		}
	}

	internal const int DeleteFunctionParameterNumber = 2;

	protected override void OnPreRender(EventArgs e)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected O, but got Unknown
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Expected O, but got Unknown
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Expected O, but got Unknown
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)local)
		{
			throw new SPException(SPResource.GetString("NoFarmObject", new object[0]));
		}
		base.OnPreRender(e);
		SPRibbon current = SPRibbon.GetCurrent((Page)this);
		if (current != null)
		{
			((Ribbon)(object)current).CommandUIVisible = true;
			((Ribbon)(object)current).MakeTabAvailable("Ribbon.Read");
			((Ribbon)(object)current).MakeTabAvailable("Ribbon.ManageTrust");
			((Ribbon)(object)current).InitialTabId = "Ribbon.ManageTrust";
			((Ribbon)(object)current).Minimized = false;
			ScriptLink.RegisterScriptAfterUI((Control)this, Page, "SP.Runtime.js", false, true);
			ScriptLink.RegisterScriptAfterUI((Control)this, Page, "SP.js", false, true);
			ScriptLink.RegisterScriptAfterUI((Control)this, Page, "CUI.js", false, true);
			ScriptLink.RegisterScriptAfterUI((Control)this, Page, "SP.UI.Admin.js", false, true);
			SPRibbonScriptManager val = new SPRibbonScriptManager();
			List<IRibbonCommand> list = new List<IRibbonCommand>();
			list.Add((IRibbonCommand)new SPRibbonCommand("ManageTrustTab"));
			list.Add((IRibbonCommand)new SPRibbonCommand("ManageTrustOperationsGroup"));
			list.Add((IRibbonCommand)(object)new ManageTrustNavigateCommand("CreateNewTrust", new string[1] { "ManageServiceFarmTrust.aspx" }, ManageTrustNavigateOptions.ModalDialog, alwaysEnabled: true, IsDeleteMethod: false));
			list.Add((IRibbonCommand)(object)new ManageTrustNavigateCommand("TrustOperation_Edit", new string[1] { "editUrl" }, ManageTrustNavigateOptions.SelectionAttributeTarget | ManageTrustNavigateOptions.ModalDialog, alwaysEnabled: false, IsDeleteMethod: false));
			list.Add((IRibbonCommand)(object)new ManageTrustNavigateCommand("TrustOperation_Delete", new string[2] { "name", "Id" }, null, alwaysEnabled: false, IsDeleteMethod: true));
			val.RegisterGetCommandsFunction((Control)this, "getGlobalCommands", (IEnumerable<IRibbonCommand>)list);
			val.RegisterCommandEnabledFunction((Control)this, "commandEnabled", (IEnumerable<IRibbonCommand>)list);
			val.RegisterHandleCommandFunction((Control)this, "handleCommand", (IEnumerable<IRibbonCommand>)list);
			val.RegisterPageComponent((Control)this, "SP.UI.Admin.debug.js", "/_layouts/SP.UI.Admin.debug.js", "SP.UI.Admin.ManageTrustPageComponent");
		}
	}

	protected void ManageTrustGridView_RowDataBound(object sender, GridViewRowEventArgs args)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)local)
		{
			throw new SPException(SPResource.GetString("NoFarmObject", new object[0]));
		}
		if (args != null && args.Row.RowType == DataControlRowType.DataRow && args.Row.DataItem is DataRowView dataRowView)
		{
			args.Row.Attributes.Add("onclick", "SP.UI.Admin.ManageTrustPageComponent.onItemSelected(this);");
			string value = dataRowView["EditUrl"] as string;
			if (!string.IsNullOrEmpty(value))
			{
				args.Row.Attributes.Add("editUrl", value);
			}
			string value2 = dataRowView["Id"] as string;
			if (!string.IsNullOrEmpty(value2))
			{
				args.Row.Attributes.Add("Id", value2);
			}
			string value3 = dataRowView["Name"] as string;
			if (!string.IsNullOrEmpty(value3))
			{
				args.Row.Attributes.Add("name", value3);
			}
			string value4 = dataRowView["TrustType"] as string;
			if (!string.IsNullOrEmpty(value4))
			{
				args.Row.Attributes.Add("trustType", value4);
			}
		}
	}

	internal static SPSecurityTokenServiceManager GetSTSManager()
	{
		SPSecurityTokenServiceManager local = SPSecurityTokenServiceManager.Local;
		if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1667721529u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "No SPSecurityTokenServiceManager found.");
			throw new InvalidOperationException();
		}
		return local;
	}

	public void RaisePostBackEvent(string eventArgument)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			return;
		}
		if (string.IsNullOrEmpty(eventArgument))
		{
			throw new ArgumentNullException("eventArgument");
		}
		Guid guid;
		try
		{
			guid = new Guid(eventArgument);
		}
		catch (FormatException)
		{
			ULS.SendTraceTag(1667721776u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "{0} is not a valid Guid.", new object[1] { eventArgument });
			throw;
		}
		SPLongOperation val = new SPLongOperation(Page);
		try
		{
			val.Begin();
			SPFarm localOrThrow = SPFarm.LocalOrThrow;
			object obj = localOrThrow.GetObject(guid);
			SPTrustedRootAuthorityManager localOrThrow2 = SPTrustedRootAuthorityManager.LocalOrThrow;
			if (obj is SPTrustedRootAuthority)
			{
				((SPPersistedChildCollection<SPTrustedRootAuthority>)(object)localOrThrow2.RootAuthorities).Remove(guid);
			}
			else
			{
				SPSecurityTokenServiceManager sTSManager = GetSTSManager();
				string name = ((SPPersistedObject)(SPTrustedAccessProvider)obj).Name;
				((SPPersistedChildCollection<SPTrustedAccessProvider>)(object)sTSManager.TrustedAccessProviders).Remove(guid);
				SPTrustedRootAuthority rootAuthorityByName = TrustBasePage.GetRootAuthorityByName(name);
				if ((SPPersistedObject)(object)rootAuthorityByName != (SPPersistedObject)null)
				{
					((SPPersistedChildCollection<SPTrustedRootAuthority>)(object)localOrThrow2.RootAuthorities).Remove(((SPPersistedObject)rootAuthorityByName).Id);
				}
			}
			val.End("ManageTrust.aspx");
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
