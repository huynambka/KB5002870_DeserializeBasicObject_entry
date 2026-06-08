using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.FileServices.Exceptions;
using Microsoft.FileServices.StsomWrappers;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.FileServices.SitesApi;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "fieldValueSet", RequiredRight = ResourceRight.None, ServerTypeId = "97DAA211-5BA1-44CC-BED1-7111F9B68951", ClientLibraryTargets = ClientLibraryTargets.RESTful, ETagPropertyName = "ETagWithoutQuotes", ExpandoFieldsPropertyName = "FieldNames", GetExpandoFieldValueMethodName = "GetValueForField", PatchUpdateMethodClientName = "Update")]
internal class FieldValueSet : IEntityTagComparer
{
	private readonly Dictionary<string, object> m_fieldValues = new Dictionary<string, object>();

	private readonly ISPListItemWrapper m_spListItemWrapper;

	private static readonly Guid HideUnserializableValuesKillSwitch = Guid.Parse("168ad513-459f-4713-a5b8-92ca57e6b392");

	public string[] FieldNames => m_fieldValues.Keys.ToArray();

	internal string ETag => m_spListItemWrapper.ETag;

	internal string ETagWithoutQuotes
	{
		get
		{
			if (ETag != null)
			{
				return ETag.Replace("\"", "");
			}
			return null;
		}
	}

	public FieldValueSet(ISPListItemWrapper spListItemWrapper, ISPFieldWrapperValueSource fieldValueSource = null)
	{
		if (spListItemWrapper == null)
		{
			throw new ArgumentNullException("spListItemWrapper");
		}
		m_spListItemWrapper = spListItemWrapper;
		RESTfulQuery relativeQuery = GetInitializedRelativeQuery();
		if (relativeQuery != null && relativeQuery.ShouldSelectProperty("view.contentType", excludeFromDefaultRetrieval: true))
		{
			ISPContentTypeWrapper contentType = m_spListItemWrapper.List.GetContentType(m_spListItemWrapper.ContentTypeId);
			if (contentType != null)
			{
				foreach (ISPFieldLinkWrapper fieldLink in contentType.FieldLinks)
				{
					relativeQuery.Select.Properties.Add(fieldLink.Name, null);
				}
			}
		}
		fieldValueSource = fieldValueSource ?? spListItemWrapper;
		foreach (Tuple<ISPFieldWrapper, bool> item3 in from x in m_spListItemWrapper.List.Fields
			select Tuple.Create(x, relativeQuery != null && relativeQuery.ShouldSelectProperty(x.InternalName, excludeFromDefaultRetrieval: true)) into x
			where (!x.Item1.Hidden && x.Item1.ShowInDisplayForm) || x.Item2
			select x)
		{
			ISPFieldWrapper item = item3.Item1;
			bool item2 = item3.Item2;
			try
			{
				string internalName = item.InternalName;
				object fieldValue = fieldValueSource.GetFieldValue(item);
				if (fieldValue == null)
				{
					continue;
				}
				SPFieldLookupValue val = (SPFieldLookupValue)((fieldValue is SPFieldLookupValue) ? fieldValue : null);
				if (val != null)
				{
					if (item2)
					{
						SetFieldValue(internalName, val.LookupValue);
					}
					SetFieldValue(internalName + "LookupId", val.LookupId.ToString());
				}
				else
				{
					SetFieldValue(internalName, fieldValue);
				}
			}
			catch (ArgumentException)
			{
				SPTracer.Instance.SendTraceTag(TaggingUtilities.ReserveTag(19997065u), (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Unabled to resolve value for column {0}", item.InternalName);
			}
		}
	}

	public static void SetAutoExpandFields()
	{
		RESTfulQuery initializedRelativeQuery = GetInitializedRelativeQuery();
		if (initializedRelativeQuery != null && (initializedRelativeQuery.Select.IsEmpty || initializedRelativeQuery.Select.HasWildcard))
		{
			initializedRelativeQuery.Select.HasWildcard = true;
			if (!initializedRelativeQuery.Expand.Properties.ContainsKey("fields"))
			{
				initializedRelativeQuery.Expand.Properties.Add("fields", new RestSelectExpandQuery());
			}
		}
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredRight = ResourceRight.None)]
	public object GetValueForField(string fieldName)
	{
		m_fieldValues.TryGetValue(fieldName, out var value);
		return value;
	}

	public void SetFieldValue(string fieldName, object fieldValue)
	{
		if (fieldName == null)
		{
			throw new ArgumentNullException("fieldName");
		}
		if (fieldValue != null)
		{
			m_fieldValues[fieldName] = fieldValue;
		}
	}

	[ClientCallableMethod(OperationType = OperationType.Default, ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredRight = ResourceRight.None)]
	public FieldValueSet Update(IDictionary<string, object> requestValues)
	{
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Invalid comparison between Unknown and I4
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Invalid comparison between Unknown and I4
		using ISPReliabilityMonitorWrapper iSPReliabilityMonitorWrapper = SPObjectFactory.Instance.GetReliabilityMonitor(MonitoringDataProvider.UpdateListItemFieldsMonitoringData.APIName, TaggingUtilities.ReserveTag(20015246u), TaggingUtilities.ReserveTag(20015247u), TaggingUtilities.ReserveTag(20015248u));
		try
		{
			ProxyContext currentProxyContext = SPObjectFactory.Instance.CurrentProxyContext;
			if (currentProxyContext == null)
			{
				throw new InvalidOperationException("Update is being executed in an unknown state");
			}
			ISPListWrapper list = m_spListItemWrapper.List;
			Dictionary<string, ClientValue> dictionary = new Dictionary<string, ClientValue>();
			foreach (KeyValuePair<string, object> requestValue in requestValues)
			{
				ClientValue clientValue = requestValue.Value as ClientValue;
				if (clientValue == null)
				{
					clientValue = new ServerObjectClientValue(currentProxyContext, requestValue.Value);
				}
				string text = requestValue.Key;
				if (!string.IsNullOrEmpty(text))
				{
					text = SPListItemEntityMetadata.GetEntityPropertyName(text);
				}
				ISPFieldWrapper iSPFieldWrapper = list.GetField(text);
				if (iSPFieldWrapper == null && text.EndsWith("LookupId", StringComparison.Ordinal))
				{
					string text2 = text.Substring(0, text.Length - 8);
					iSPFieldWrapper = list.GetField(text2);
					if (iSPFieldWrapper != null)
					{
						if ((int)iSPFieldWrapper.Type == 7 || (int)iSPFieldWrapper.Type == 20)
						{
							text = text2 + "Id";
						}
						else
						{
							iSPFieldWrapper = null;
						}
					}
				}
				if (iSPFieldWrapper == null)
				{
					throw new BadArgumentFileServiceException(MonitoringDataProvider.UpdateListItemFieldsMonitoringData, exposeMessageToClient: true, isExpected: true, null, "Field '" + requestValue.Key + "' is not recognied");
				}
				dictionary.Add(text, clientValue);
			}
			if (dictionary.Count > 0)
			{
				m_spListItemWrapper.Update(new NamedClientValueCollection(dictionary));
			}
			FieldValueSet result = new FieldValueSet(m_spListItemWrapper);
			iSPReliabilityMonitorWrapper.Success();
			return result;
		}
		catch (Exception e)
		{
			Exception ex = FileServiceErrorHandler.HandleException(MonitoringDataProvider.UpdateListItemFieldsMonitoringData, e, iSPReliabilityMonitorWrapper);
			if (ex != null)
			{
				throw ex;
			}
			throw;
		}
	}

	bool IEntityTagComparer.Matches(string currentETag)
	{
		string expectedETag;
		return ((IEntityTagComparer)this).Matches(currentETag, out expectedETag);
	}

	bool IEntityTagComparer.Matches(string currentETag, out string expectedETag)
	{
		expectedETag = ETag;
		return currentETag == expectedETag;
	}

	private static RESTfulQuery GetInitializedRelativeQuery()
	{
		RESTfulQuery currentRelativeQuery = SPObjectFactory.Instance.CurrentRelativeQuery;
		if (currentRelativeQuery == null)
		{
			return null;
		}
		if (currentRelativeQuery.Select == null)
		{
			currentRelativeQuery.Select = new RestSelectExpandQuery();
		}
		if (currentRelativeQuery.Expand == null)
		{
			currentRelativeQuery.Expand = new RestSelectExpandQuery();
		}
		return currentRelativeQuery;
	}
}
