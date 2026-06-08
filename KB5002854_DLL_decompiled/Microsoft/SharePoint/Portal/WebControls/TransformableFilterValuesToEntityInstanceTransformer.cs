using System.Collections.Generic;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[WebPartTransformer(typeof(ITransformableFilterValues), typeof(IEntityInstanceProvider))]
public sealed class TransformableFilterValuesToEntityInstanceTransformer : WebPartTransformer, IEntityInstanceProvider
{
	private IList<IEntity> consumerEntities;

	private ITransformableFilterValues provider;

	private string systemName;

	private string entityName;

	private string entityNamespace;

	private IEntity selectedConsumerEntity;

	private ILobSystemInstance selectedConsumerSystemInstance;

	private IMetadataCatalog metadataCatalog;

	private string providerKey;

	public IEntity SelectedConsumerEntity
	{
		get
		{
			if (selectedConsumerEntity == null)
			{
				if (!string.IsNullOrEmpty(entityName) && !string.IsNullOrEmpty(entityNamespace))
				{
					selectedConsumerEntity = BdcUtility.GetEntity(MetadataCatalog, entityNamespace, entityName);
				}
				else if (consumerEntities.Count == 1)
				{
					using IEnumerator<IEntity> enumerator = consumerEntities.GetEnumerator();
					if (enumerator.MoveNext())
					{
						IEntity current = enumerator.Current;
						selectedConsumerEntity = current;
					}
				}
			}
			return selectedConsumerEntity;
		}
		set
		{
			selectedConsumerEntity = value;
			if (selectedConsumerEntity != null)
			{
				entityName = ((IMetadataStruct)selectedConsumerEntity).Name;
				entityNamespace = ((IDataClass)selectedConsumerEntity).Namespace;
			}
		}
	}

	internal ILobSystemInstance SelectedConsumerSystemInstance
	{
		get
		{
			if (selectedConsumerSystemInstance == null && !string.IsNullOrEmpty(systemName))
			{
				selectedConsumerSystemInstance = BdcUtility.GetLobSystemInstance(MetadataCatalog, entityNamespace, entityName, systemName);
			}
			return selectedConsumerSystemInstance;
		}
		set
		{
			selectedConsumerSystemInstance = value;
			if (selectedConsumerSystemInstance != null)
			{
				systemName = ((IMetadataStruct)selectedConsumerSystemInstance).Name;
			}
		}
	}

	internal ITransformableFilterValues FilterValues => provider;

	private IMetadataCatalog MetadataCatalog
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

	private string ProviderKey
	{
		get
		{
			if (providerKey == null)
			{
				if (provider.ParameterValues == null || provider.ParameterValues.Count < 1)
				{
					return null;
				}
				providerKey = provider.ParameterValues[0];
			}
			return providerKey;
		}
	}

	public IEntityInstance GetEntityInstance(IView desiredView)
	{
		string text = ProviderKey;
		if (SelectedConsumerEntity == null || SelectedConsumerSystemInstance == null || text == null)
		{
			return null;
		}
		return BdcUtility.FindEntity(SelectedConsumerEntity, SelectedConsumerEntity.GetDefaultSpecificFinderView().Name, text, SelectedConsumerSystemInstance);
	}

	public string GetEntityInstanceId()
	{
		return EntityInstanceIdEncoder.EncodeEntityInstanceId(new object[1] { ProviderKey });
	}

	public void SetConsumerEntities(IList<IEntity> entities)
	{
		consumerEntities = entities;
	}

	public void SetConsumerSystemInstance(ILobSystemInstance systemInstance)
	{
		SelectedConsumerSystemInstance = systemInstance;
	}

	internal IList<IEntity> GetConsumerEntities()
	{
		return consumerEntities;
	}

	public override Control CreateConfigurationControl()
	{
		if (consumerEntities == null || consumerEntities.Count != 1)
		{
			return new TransformableFilterValuesToEntityInstanceWizard(this);
		}
		return null;
	}

	public override object Transform(object providerData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		provider = (ITransformableFilterValues)providerData;
		return this;
	}

	protected override void LoadConfigurationState(object savedState)
	{
		if (savedState != null)
		{
			string[] array = (string[])savedState;
			if (array.Length != 3)
			{
				ULS.SendTraceTag(926036067u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Invalid configuration state in TransformableFilterValuesToEntityInstanceTransformer.LoadConfigurationState");
				systemName = null;
				entityName = null;
				entityNamespace = null;
			}
			systemName = array[0];
			entityName = array[1];
			entityNamespace = array[2];
		}
	}

	protected override object SaveConfigurationState()
	{
		return new string[3] { systemName, entityName, entityNamespace };
	}
}
