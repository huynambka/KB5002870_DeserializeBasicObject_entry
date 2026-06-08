using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.MobileControls;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class BusinessDataDetailsWebPartMobileAdapter : WebPartMobileAdapter
{
	private IView m_view;

	private IEntityInstance m_entityInstance;

	protected BusinessDataDetailsWebPart Control
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return ((WebPartMobileAdapter)this).Control as BusinessDataDetailsWebPart;
		}
	}

	private IView GetBdcView
	{
		get
		{
			if (m_view == null)
			{
				m_view = Control.GetBdcView();
			}
			return m_view;
		}
	}

	private IEntityInstance EntityInstance
	{
		get
		{
			if (m_entityInstance == null)
			{
				IEntityInstanceProvider entityInstanceProvider = Control.GetEntityInstanceProvider();
				if (entityInstanceProvider != null)
				{
					m_entityInstance = entityInstanceProvider.GetEntityInstance(GetBdcView);
				}
			}
			return m_entityInstance;
		}
	}

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	protected override void CreateControlsForSummaryView()
	{
		CreateControlsForWebPartHeader();
		CreateControlsForBusinessDataDetails();
	}

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	protected override void CreateControlsForDetailView()
	{
	}

	protected string ConstructErrorMessage(Exception ex, bool execution)
	{
		return BdcUtility.ConstructErrorMessage(ex, Control.LobSystemInstance, Control.BdcEntity, execution, displayCredentialsLink: false);
	}

	private void CreateControlsForWebPartHeader()
	{
		Image image = ((WebPartMobileAdapter)this).CreateWebPartIcon((WebPartIconLink)0);
		image.BreakAfter = false;
		((WebPartMobileAdapter)this).Controls.Add(image);
		((WebPartMobileAdapter)this).Controls.Add(((WebPartMobileAdapter)this).CreateWebPartLabel());
	}

	private void CreateControlsForBusinessDataDetails()
	{
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected O, but got Unknown
		try
		{
			List<string> fields = Control.Fields;
			if (fields == null)
			{
				return;
			}
			IView getBdcView = GetBdcView;
			if (getBdcView == null)
			{
				return;
			}
			IFieldCollection fields2 = getBdcView.Fields;
			Hashtable hashtable = new Hashtable();
			foreach (IField item in (IEnumerable<IField>)fields2)
			{
				hashtable[item.Name] = item;
			}
			IEntityInstance entityInstance = EntityInstance;
			if (entityInstance == null)
			{
				return;
			}
			foreach (string item2 in fields)
			{
				CreateControlsForFieldValue((IField)hashtable[item2], ((IFieldValueDictionary)entityInstance)[item2]);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1698183009u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, ex.ToString());
			throw new SPException(ConstructErrorMessage(ex, execution: true));
		}
	}

	private void CreateControlsForFieldValue(IField field, object fieldValue)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected O, but got Unknown
		if (field == null)
		{
			return;
		}
		Label label = new Label();
		label.Text = BdcUtility.GetLocalizedName(field);
		label.StyleReference = "MobileFieldLabelStyle";
		label.BreakAfter = false;
		((WebPartMobileAdapter)this).Controls.Add(label);
		((WebPartMobileAdapter)this).Controls.Add((Control)new SPMobileRightToLeftMark());
		Label label2 = new Label();
		label2.Text = StringResourceManager.GetString((LocStringId)1745);
		label2.StyleReference = "MobileFieldLabelStyle";
		label2.BreakAfter = false;
		((WebPartMobileAdapter)this).Controls.Add(label2);
		((WebPartMobileAdapter)this).Controls.Add((Control)new SPMobileNoBreakSpace());
		Label label3 = new Label();
		string text = string.Empty;
		if ("System.DateTime" == field.TypeDescriptor.InterpretedTypeName && fieldValue is DateTime dateTime)
		{
			if (dateTime != DateTime.MinValue)
			{
				SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
				text = SPUtility.FormatDate(contextWeb, contextWeb.RegionalSettings.TimeZone.LocalTimeToUTC(dateTime), (SPDateFormat)0);
			}
		}
		else if (fieldValue != null)
		{
			text = fieldValue.ToString();
		}
		label3.Text = text;
		((WebPartMobileAdapter)this).Controls.Add(label3);
	}
}
