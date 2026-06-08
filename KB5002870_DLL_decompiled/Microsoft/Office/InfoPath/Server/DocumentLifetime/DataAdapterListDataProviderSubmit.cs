using System;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class DataAdapterListDataProviderSubmit : DataAdapter, IBinarySerializable
{
	private Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapterListDataProviderSubmit _solutionDataAdapter;

	private string _name;

	internal override string Name => _name;

	internal override Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapter SolutionAdapter => _solutionDataAdapter;

	internal override AdapterType Type => AdapterType.ListProviderSubmit;

	internal Guid ListId
	{
		get
		{
			DataAdapterListDataProvider parentQueryAdpater = GetParentQueryAdpater();
			return parentQueryAdpater.ListId;
		}
		set
		{
			DataAdapterListDataProvider parentQueryAdpater = GetParentQueryAdpater();
			parentQueryAdpater.ListId = value;
		}
	}

	internal string SiteUrl
	{
		get
		{
			DataAdapterListDataProvider parentQueryAdpater = GetParentQueryAdpater();
			return parentQueryAdpater.SiteUrl;
		}
		set
		{
			DataAdapterListDataProvider parentQueryAdpater = GetParentQueryAdpater();
			parentQueryAdpater.SiteUrl = value;
		}
	}

	internal SPContentTypeId ContentTypeId
	{
		get
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			DataAdapterListDataProvider parentQueryAdpater = GetParentQueryAdpater();
			return parentQueryAdpater.ContentTypeId;
		}
		set
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			DataAdapterListDataProvider parentQueryAdpater = GetParentQueryAdpater();
			parentQueryAdpater.ContentTypeId = value;
		}
	}

	internal ListProviderQueryInformation QueryInformation
	{
		get
		{
			DataAdapterListDataProvider parentQueryAdpater = GetParentQueryAdpater();
			return parentQueryAdpater.QueryInformation;
		}
	}

	internal DataAdapterListDataProviderSubmit(Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapterListDataProviderSubmit solutionDataAdapter, Document document)
		: base(document)
	{
		_solutionDataAdapter = solutionDataAdapter;
		_name = _solutionDataAdapter.Name;
	}

	internal DataAdapterListDataProviderSubmit(EnhancedBinaryReader reader)
	{
		_name = reader.ReadString();
		BaseDeserialize(reader);
	}

	internal override void FinishDeserialization(Document document)
	{
		base.FinishDeserialization(document);
		_solutionDataAdapter = (Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapterListDataProviderSubmit)document.Solution.DataAdapters[Name];
	}

	void IBinarySerializable.Serialize(EnhancedBinaryWriter writer)
	{
		writer.Write(_name);
		BaseSerialize(writer);
	}

	private void ExecuteInternal(XPathNavigator input)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		string dataObjectName = _solutionDataAdapter.DataObjectName;
		bool flag = !string.IsNullOrEmpty(dataObjectName);
		if (flag)
		{
			ULS.ShipAssertTag(1831888756u, ULSCat.msoulscat_formservices_runtime_dataconnections, !flag, "Submit to WSS list called for adapter bound to secondary data source");
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ServerGenericError);
		}
		ListProviderQueryInformation queryInformation = QueryInformation;
		if (queryInformation != null && queryInformation.Remote)
		{
			ULS.ShipAssertTag(1831888757u, ULSCat.msoulscat_formservices_runtime_dataconnections, !queryInformation.Remote, "Submit to WSS list called for adapter bound to remote location.");
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ServerGenericError);
		}
		DatabaseHelper.CheckErrorBoard(_document, SolutionAdapter, null);
		XPathNavigator xPathNavigator;
		if (input != null)
		{
			xPathNavigator = input.SelectSingleNode("//*[local-name() = 'dataFields']");
			if (xPathNavigator == null)
			{
				throw OMExceptionManager.CreateOMArgumentException("input");
			}
		}
		else
		{
			xPathNavigator = _document.MainXml.CreateNavigator().SelectSingleNode("//*[local-name() = 'dataFields']");
		}
		string siteUrl = null;
		if (!string.IsNullOrEmpty(SiteUrl))
		{
			siteUrl = SiteUrl;
		}
		using RoundTripTimeMonitoredScope roundTripTimeMonitoredScope = new RoundTripTimeMonitoredScope(RoundTripType.DataConnection, Name);
		if (queryInformation == null)
		{
			_solutionDataAdapter.Execute(siteUrl, ListId, ContentTypeId, base.Document, xPathNavigator);
		}
		else
		{
			_solutionDataAdapter.Execute(queryInformation, base.Document, xPathNavigator);
		}
		if (base.Document != null && base.Document.Solution != null)
		{
			roundTripTimeMonitoredScope.Solution = base.Document.Solution;
		}
	}

	internal override void Execute()
	{
		ExecuteInternal(null);
	}

	internal void Execute(XPathNavigator input)
	{
		ExecuteInternal(input);
	}

	internal override bool NeedsSerialization()
	{
		return false;
	}

	private DataAdapterListDataProvider GetParentQueryAdpater()
	{
		if (!(base.Document.GetDefaultQueryAdapter() is DataAdapterListDataProvider result))
		{
			ULS.SendTraceTag(1831888759u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium, "Solution {0} does not have SharePoint List query adapter corresponding to Submit adapter", base.Document.Solution.Information.SolutionId.DisplayValue);
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ServerGenericError);
		}
		return result;
	}

	internal string GetPublicContentTypeId()
	{
		DataAdapterListDataProvider parentQueryAdpater = GetParentQueryAdpater();
		return parentQueryAdpater.GetPublicContentTypeId();
	}

	internal Guid GetPublicListId()
	{
		DataAdapterListDataProvider parentQueryAdpater = GetParentQueryAdpater();
		return parentQueryAdpater.GetPublicListId();
	}

	internal string GetPublicSiteUrl()
	{
		DataAdapterListDataProvider parentQueryAdpater = GetParentQueryAdpater();
		return parentQueryAdpater.GetPublicSiteUrl();
	}
}
