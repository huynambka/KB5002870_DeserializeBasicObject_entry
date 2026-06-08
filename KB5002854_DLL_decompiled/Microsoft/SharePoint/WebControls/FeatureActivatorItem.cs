using System;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
public abstract class FeatureActivatorItem : UserControl
{
	private DataRowView m_drviewItem;

	private bool m_fAlternate;

	private SPFeatureDefinition m_featdef;

	protected Button btnActivate;

	protected HtmlGenericControl divFeatureStatus;

	public DataRowView DataItem
	{
		private get
		{
			return m_drviewItem;
		}
		set
		{
			m_drviewItem = value;
		}
	}

	public bool AlternatingItem
	{
		private get
		{
			return m_fAlternate;
		}
		set
		{
			m_fAlternate = value;
		}
	}

	protected string CssClass
	{
		get
		{
			if (AlternatingItem)
			{
				return "ms-featurealtrow";
			}
			return string.Empty;
		}
	}

	protected string ImageSrc
	{
		get
		{
			string text = DataBinder.Eval(DataItem, "ImageUrl", "");
			return SPHttpUtility.HtmlEncode(text);
		}
	}

	protected string ImageAlt
	{
		get
		{
			string text = DataBinder.Eval(DataItem, "ImageAlt", "");
			return SPHttpUtility.HtmlEncode(text);
		}
	}

	protected string ItemTitle
	{
		get
		{
			string text = DataBinder.Eval(DataItem, "Title", "");
			return SPHttpUtility.HtmlEncode(text);
		}
	}

	protected string ItemDesc
	{
		get
		{
			string text = DataBinder.Eval(DataItem, "Description", "");
			return SPHttpUtility.HtmlEncode(text);
		}
	}

	protected string FeatureId
	{
		get
		{
			string text = DataBinder.Eval(DataItem, "FeatureId", "");
			return SPHttpUtility.HtmlEncode(text);
		}
	}

	protected string FeatureCompatLevel
	{
		get
		{
			string text = DataBinder.Eval(DataItem, "CompatibilityLevel", "");
			return SPHttpUtility.HtmlEncode(text);
		}
	}

	protected string ButtonText => DataBinder.Eval(DataItem, "ButtonText", "");

	protected string ButtonTitle => DataBinder.Eval(DataItem, "ButtonTitle", "");

	protected string FeatureStatus => DataBinder.Eval(DataItem, "Status", "");

	protected string FeatureStatusUI => DataBinder.Eval(DataItem, "StatusUI", "");

	private FeatureActivator ParentFeatureActivator
	{
		get
		{
			Control parent = Parent;
			while (parent != null && parent.GetType().BaseType != typeof(FeatureActivator))
			{
				parent = parent.Parent;
			}
			return parent as FeatureActivator;
		}
	}

	private SPFeatureDefinition FeatureDefinition
	{
		get
		{
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			if ((SPPersistedObject)null == (SPPersistedObject)(object)m_featdef)
			{
				SPSite val = ((SPContext.Current != null) ? SPContext.Current.Site : null);
				m_featdef = SPFeatureDefinition.GetDefinition(new Guid(FeatureId), FeatureDefinitionScope, val, (SPWeb)null);
			}
			return m_featdef;
		}
	}

	private SPFeatureDefinitionScope FeatureDefinitionScope
	{
		get
		{
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			string value = DataBinder.Eval(DataItem, "FeatureDefinitionScope", "");
			return (SPFeatureDefinitionScope)Enum.Parse(typeof(SPFeatureDefinitionScope), value);
		}
	}

	protected override void OnLoad(EventArgs evtargs)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Invalid comparison between Unknown and I4
		base.OnLoad(evtargs);
		btnActivate.Text = ButtonText;
		btnActivate.ToolTip = ButtonTitle;
		if (FeatureStatus == "Inactive")
		{
			divFeatureStatus.Visible = false;
		}
		SPFeatureDefinition featureDefinition = FeatureDefinition;
		if ((SPPersistedObject)null != (SPPersistedObject)(object)featureDefinition && (int)featureDefinition.Scope == 3 && FeatureStatus == "Inactive" && !SPUtility.UIVersionsAreCompatible(SPContext.Current.Web.UIVersion, featureDefinition.UIVersion))
		{
			btnActivate.Enabled = false;
		}
		divFeatureStatus.Attributes.Add("featurestatus", FeatureStatus);
	}

	protected void BtnActivateFeature_Click(object objSender, EventArgs evtargs)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I8
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		if ((long)(SPContext.Current.Site.DenyPermissionsMask & 0x40000) == 262144)
		{
			GrantAdditionalPermissionsInScope val = new GrantAdditionalPermissionsInScope((SPBasePermissions)262144);
			try
			{
				ToggleFeatureActivation();
				return;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		ToggleFeatureActivation();
	}

	private void ToggleFeatureActivation()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		FeatureActivator parentFeatureActivator = ParentFeatureActivator;
		parentFeatureActivator.ActivateFeature(new Guid(FeatureId), int.Parse(FeatureCompatLevel, CultureInfo.InvariantCulture), FeatureDefinitionScope);
	}
}
