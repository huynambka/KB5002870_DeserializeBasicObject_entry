using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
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

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:BusinessDataAssocationWebPart")]
public sealed class BusinessDataAssociationWebPart : BusinessDataListWebPart
{
	private const string O12AssociationNameProperty = "Association";

	private IList<IEntity> sourceEntities;

	private IList<IEntity> connectedEntities;

	private IList<IEntityInstanceProvider> providers = new List<IEntityInstanceProvider>();

	private string associationName = "";

	private string connectionError;

	[DefaultValue("")]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string AssociationName
	{
		get
		{
			return associationName;
		}
		set
		{
			associationName = value;
		}
	}

	protected override string ReasonForDisablingDataSource
	{
		get
		{
			if (GetAssociation() != null)
			{
				IList<IEntity> list = GetSourceEntities();
				StringBuilder stringBuilder = null;
				foreach (IEntity item in list)
				{
					if (!connectedEntities.Contains(item))
					{
						if (stringBuilder == null)
						{
							stringBuilder = new StringBuilder();
							stringBuilder.Append(StringResourceManager.GetString((LocStringId)6143));
						}
						stringBuilder.Append("<br>&nbsp;&nbsp;");
						stringBuilder.Append(SPHttpUtility.HtmlEncode(BdcUtility.GetLocalizedName((IMetadataObject)(object)item)));
					}
				}
				if (stringBuilder != null)
				{
					return stringBuilder.ToString();
				}
				if (providers.Count < list.Count)
				{
					if (connectionError != null)
					{
						return connectionError;
					}
					return GetConnectionItemsNeededMessage();
				}
			}
			return base.ReasonForDisablingDataSource;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override ToolPart[] GetToolParts()
	{
		ToolPart[] toolParts = base.GetToolParts();
		int i;
		for (i = 0; i < toolParts.Length && !(toolParts[i] is BusinessDataListToolPart); i = checked(i + 1))
		{
		}
		if (i < toolParts.Length)
		{
			toolParts[i] = (ToolPart)(object)new BusinessDataAssociationToolPart();
			return toolParts;
		}
		List<ToolPart> list = new List<ToolPart>(toolParts);
		list.Insert(0, (ToolPart)(object)new BusinessDataAssociationToolPart());
		return list.ToArray();
	}

	[LocalizableConnectionConsumer("BusinessDataWebPart_RelatedItemsConnection_Text", "BDWP Related Items", typeof(BusinessDataConsumerConnectionPoint), AllowsMultipleConnections = true)]
	public void SetEntityConsumerInterface(IEntityInstanceProvider provider)
	{
		if (provider == null)
		{
			return;
		}
		try
		{
			IList<IEntity> list = GetSourceEntities();
			provider.SetConsumerSystemInstance(base.LobSystemInstance);
			provider.SetConsumerEntities(list);
			IEntity selectedConsumerEntity = provider.SelectedConsumerEntity;
			if (selectedConsumerEntity == null || !list.Contains(selectedConsumerEntity))
			{
				return;
			}
			connectedEntities.Add(selectedConsumerEntity);
			string entityInstanceId = provider.GetEntityInstanceId();
			if (!string.IsNullOrEmpty(entityInstanceId))
			{
				string key = ((IMetadataStruct)base.BdcEntity).Id.ToString(CultureInfo.CurrentCulture) + "InstanceID";
				string b = (string)((Control)(object)this).ViewState[key];
				if (!string.Equals(entityInstanceId, b, StringComparison.Ordinal))
				{
					((DataFormWebPart)this).ParameterValues.Collection["dvt_firstrow"] = "1";
				}
				((Control)(object)this).ViewState[key] = entityInstanceId;
				providers.Add(provider);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(925989484u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exception occurred in BusinessDataDetailWebPart.SetConnectionInterface " + ex.ToString());
			connectionError = ConstructErrorMessage(ex, execution: true);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void SetDataSourceProperties()
	{
		IView bdcView = GetBdcView();
		if (bdcView != null)
		{
			bdcDataControl.AssociationName = ((IMetadataStruct)GetAssociation()).Name;
		}
		base.SetDataSourceProperties();
		if (bdcDataControl.Enabled && bdcDataControl.ParentEntityInstances.Count == 0)
		{
			foreach (IEntityInstanceProvider provider in providers)
			{
				try
				{
					bdcDataControl.ParentEntityInstances.Add(provider.GetEntityInstance(null));
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(964328034u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, ex.ToString());
					OverrideMessage(ConstructErrorMessage(ex, execution: true), isError: true, encode: false);
				}
			}
		}
		bdcDataControl.Mode = (BdcDataSourceMode)2;
	}

	private IList<IEntity> GetSourceEntities()
	{
		if (sourceEntities == null)
		{
			IAssociation val = null;
			try
			{
				if (base.BdcEntity != null)
				{
					val = GetAssociation();
					sourceEntities = new List<IEntity>();
					foreach (INamedEntityDictionary value in ((IReadOnlyDictionary<string, INamedEntityDictionary>)(object)val.GetSources()).Values)
					{
						foreach (IEntity value2 in ((IReadOnlyDictionary<string, IEntity>)(object)value).Values)
						{
							sourceEntities.Add(value2);
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(947206007u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, ex.ToString());
				bdcDataControl.Enabled = false;
				OverrideMessage(StringResourceManager.GetString((LocStringId)6142), isError: false, encode: false);
			}
		}
		return sourceEntities;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		connectedEntities = new List<IEntity>();
	}

	protected override bool ShouldEnableDataSource()
	{
		bool result = false;
		if (GetAssociation() != null && providers.Count != 0 && providers.Count >= GetSourceEntities().Count)
		{
			result = base.View.QueryValues.Count != 0 || base.View.RetrieveAllItems || hasConnectedQueryProviders;
		}
		return result;
	}

	protected override string PropertiesNeededMessageHtml()
	{
		if (!base.AllPropertiesSet())
		{
			return base.PropertiesNeededMessageHtml();
		}
		return GetShowToolPaneHtml() + SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)6144));
	}

	protected override bool UpgradeOrphanedProperties(IDictionary unknownProperties)
	{
		bool flag = false;
		bool flag2 = false;
		foreach (DictionaryEntry unknownProperty in unknownProperties)
		{
			if ((string)unknownProperty.Key == "Association")
			{
				AssociationName = (string)unknownProperty.Value;
				flag = true;
			}
		}
		flag2 = base.UpgradeOrphanedProperties(unknownProperties);
		if (!flag)
		{
			return flag2;
		}
		return true;
	}

	internal override View GetDefaultView()
	{
		View defaultView = base.GetDefaultView();
		if (defaultView != null)
		{
			defaultView.RetrieveAllItems = true;
		}
		return defaultView;
	}

	internal override IMethodInstance GetMethodInstanceToExecute()
	{
		IMethodInstance result = null;
		try
		{
			if (base.BdcEntity != null)
			{
				result = (IMethodInstance)(object)GetAssociation();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(947206006u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, ex.ToString());
			OverrideMessage(ConstructErrorMessage(ex, execution: false), isError: true, encode: false);
			result = null;
		}
		return result;
	}

	internal override IView GetBdcView()
	{
		IView result = null;
		IAssociation association = GetAssociation();
		if (association != null)
		{
			result = base.BdcEntity.GetAssociationView(association);
		}
		return result;
	}

	private IAssociation GetAssociation()
	{
		IAssociation result = null;
		if (base.BdcEntity != null)
		{
			result = (string.IsNullOrEmpty(AssociationName) ? BdcUtility.GetDefaultAssociation(base.BdcEntity) : ((IReadOnlyDictionary<string, IAssociation>)(object)base.BdcEntity.GetDestinationAssociations())[AssociationName]);
		}
		return result;
	}
}
