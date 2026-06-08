using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.Office.Server.Search.Query.Gateway;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[ClientCallableType(Name = "KeywordQuery", ServerTypeId = "{80173281-FFFD-47b6-9A49-312E06FF8428}", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class KeywordQuery : Query
{
	private SPTimeZone _TimeZone;

	private KeywordQueryPropertiesType_Client keywordQueryProperties_Client;

	public StringCollection SelectProperties => KeywordQueryProperties.SelectProperties;

	[ClientCallableProperty(Name = "SelectProperties", RequiredRight = ResourceRight.None)]
	public ClientStringCollection SelectProperties_Client => new ClientStringCollection(KeywordQueryProperties.SelectProperties);

	[ClientCallableProperty(RequiredRight = ResourceRight.None)]
	public SortCollection SortList => KeywordQueryProperties.SortList;

	[ClientCallableProperty(RequiredRight = ResourceRight.None)]
	public bool EnableSorting
	{
		get
		{
			return KeywordQueryProperties.EnableSorting;
		}
		set
		{
			KeywordQueryProperties.EnableSorting = value;
		}
	}

	[ClientCallableProperty(RequiredRight = ResourceRight.None)]
	public ReorderingRuleCollection ReorderingRules
	{
		get
		{
			return KeywordQueryProperties.ReorderingRules;
		}
		set
		{
			KeywordQueryProperties.ReorderingRules = value;
		}
	}

	[ClientCallableProperty(RequiredRight = ResourceRight.None)]
	public string HiddenConstraints
	{
		get
		{
			return KeywordQueryProperties.HiddenConstraints;
		}
		set
		{
			KeywordQueryProperties.HiddenConstraints = value;
		}
	}

	public bool EnableUrlSmashing
	{
		get
		{
			return KeywordQueryProperties.EnableUrlSmashing;
		}
		set
		{
			KeywordQueryProperties.EnableUrlSmashing = value;
		}
	}

	public SPTimeZone TimeZone
	{
		get
		{
			return _TimeZone;
		}
		set
		{
			_TimeZone = value;
			KeywordQueryProperties.TimeZoneID = ((value != null) ? value.ID : (-1));
		}
	}

	[ClientCallableProperty(Name = "TimeZoneId", RequiredRight = ResourceRight.None)]
	public int TimeZoneId
	{
		get
		{
			if (_TimeZone == null)
			{
				return -1;
			}
			return _TimeZone.ID;
		}
		set
		{
			TimeZone = TimeZoneManager.LookupTimeZone(value);
		}
	}

	[ClientCallableProperty(Name = "UseOLSQuery", RequiredRight = ResourceRight.None)]
	public int UseOLSQuery
	{
		get
		{
			return base.QueryProperties.UseOLSQuery;
		}
		set
		{
			base.QueryProperties.UseOLSQuery = value;
		}
	}

	[ClientCallableProperty(Name = "OLSQuerySession", RequiredRight = ResourceRight.None)]
	public string OLSQuerySession
	{
		get
		{
			return base.QueryProperties.OLSQuerySession;
		}
		set
		{
			base.QueryProperties.OLSQuerySession = value;
		}
	}

	public StringCollection RefinementFilters
	{
		get
		{
			return KeywordQueryProperties.RefinementFilters;
		}
		set
		{
			KeywordQueryProperties.RefinementFilters = value;
		}
	}

	[ClientCallableProperty(Name = "RefinementFilters", RequiredRight = ResourceRight.None)]
	public ClientStringCollection RefinementFilters_Client
	{
		get
		{
			return new ClientStringCollection(KeywordQueryProperties.RefinementFilters);
		}
		set
		{
			KeywordQueryProperties.RefinementFilters = value.ToStringCollection();
		}
	}

	public string TrimDuplicatesOnProperty
	{
		get
		{
			return KeywordQueryProperties.TrimDuplicatesOnProperty;
		}
		set
		{
			KeywordQueryProperties.TrimDuplicatesOnProperty = value;
		}
	}

	public int TrimDuplicatesKeepCount
	{
		get
		{
			return KeywordQueryProperties.TrimDuplicatesKeepCount;
		}
		set
		{
			KeywordQueryProperties.TrimDuplicatesKeepCount = value;
		}
	}

	[ClientCallableProperty(RequiredRight = ResourceRight.None)]
	public long TrimDuplicatesIncludeId
	{
		get
		{
			return KeywordQueryProperties.TrimDuplicatesIncludeId;
		}
		set
		{
			KeywordQueryProperties.TrimDuplicatesIncludeId = value;
		}
	}

	public SpellcheckMode EnableSpellcheck
	{
		get
		{
			return KeywordQueryProperties.EnableSpellcheck;
		}
		set
		{
			KeywordQueryProperties.EnableSpellcheck = value;
		}
	}

	public bool EnableFQL
	{
		get
		{
			return KeywordQueryProperties.EnableFQL;
		}
		set
		{
			KeywordQueryProperties.EnableFQL = value;
		}
	}

	[ClientCallableProperty(RequiredRight = ResourceRight.None)]
	public string Refiners
	{
		get
		{
			return KeywordQueryProperties.Refiners;
		}
		set
		{
			KeywordQueryProperties.Refiners = value;
		}
	}

	public IDictionary<string, IList<RefinementInterval>> CustomRefinementIntervals
	{
		get
		{
			return KeywordQueryProperties.CustomRefinementIntervals;
		}
		set
		{
			KeywordQueryProperties.CustomRefinementIntervals = value;
		}
	}

	public int MaxShallowRefinementHits
	{
		get
		{
			return KeywordQueryProperties.MaxShallowRefinementHits;
		}
		set
		{
			KeywordQueryProperties.MaxShallowRefinementHits = value;
		}
	}

	public int MaxSummaryLength
	{
		get
		{
			return KeywordQueryProperties.MaxSummaryLength;
		}
		set
		{
			KeywordQueryProperties.MaxSummaryLength = value;
		}
	}

	public int MaxUrlLength
	{
		get
		{
			return KeywordQueryProperties.MaxUrlLength;
		}
		set
		{
			KeywordQueryProperties.MaxUrlLength = value;
		}
	}

	public ResubmitFlag ResubmitFlags
	{
		get
		{
			return KeywordQueryProperties.ResubmitFlags;
		}
		set
		{
			KeywordQueryProperties.ResubmitFlags = value;
		}
	}

	public string SimilarTo
	{
		get
		{
			return KeywordQueryProperties.SimilarTo;
		}
		set
		{
			KeywordQueryProperties.SimilarTo = value;
		}
	}

	public SimilarType SimilarType
	{
		get
		{
			return KeywordQueryProperties.SimilarType;
		}
		set
		{
			KeywordQueryProperties.SimilarType = value;
		}
	}

	public bool SortSimilar
	{
		get
		{
			return KeywordQueryProperties.SortSimilar;
		}
		set
		{
			KeywordQueryProperties.SortSimilar = value;
		}
	}

	public string UserContextGroupID
	{
		get
		{
			return KeywordQueryProperties.UserContextGroupID;
		}
		set
		{
			KeywordQueryProperties.UserContextGroupID = value;
		}
	}

	public string UserContextData
	{
		get
		{
			return KeywordQueryProperties.UserContextData;
		}
		set
		{
			KeywordQueryProperties.UserContextData = value;
		}
	}

	[ClientCallableProperty(RequiredRight = ResourceRight.None)]
	public string CollapseSpecification
	{
		get
		{
			return KeywordQueryProperties.CollapseSpecification;
		}
		set
		{
			KeywordQueryProperties.CollapseSpecification = value;
		}
	}

	public long GenerationId
	{
		get
		{
			return KeywordQueryProperties.GenerationId;
		}
		set
		{
			KeywordQueryProperties.GenerationId = value;
		}
	}

	public bool IsCachable
	{
		get
		{
			return KeywordQueryProperties.IsCachable;
		}
		set
		{
			KeywordQueryProperties.IsCachable = value;
		}
	}

	public string SearchTerms => base.QueryProxy.GetSearchTerms(KeywordQueryProperties);

	internal KeywordQueryProperties KeywordQueryProperties => base.QueryProperties as KeywordQueryProperties;

	[ClientCallableProperty(Name = "Properties", RequiredRight = ResourceRight.None)]
	public KeywordQueryPropertiesType_Client KeywordQueryProperties_Client
	{
		get
		{
			if (keywordQueryProperties_Client == null)
			{
				keywordQueryProperties_Client = new KeywordQueryPropertiesType_Client(KeywordQueryProperties);
			}
			return keywordQueryProperties_Client;
		}
	}

	public KeywordQuery(SPSite site)
		: base(site)
	{
	}

	public KeywordQuery(SPWeb web)
		: base(web)
	{
	}

	[ClientCallableMethod(RequiredRight = ResourceRight.None)]
	public KeywordQuery()
		: base((SPWeb)null)
	{
	}

	[Obsolete]
	public KeywordQuery(string Application)
		: base(Application)
	{
	}

	public KeywordQuery(ServerContext context)
		: base(context)
	{
	}

	public KeywordQuery(SearchServiceApplicationProxy Proxy)
		: base(Proxy)
	{
	}

	internal KeywordQuery(SearchServiceApplication Application)
		: base(Application)
	{
	}

	internal override void SerializeQuery(XmlTextWriter xmlWriter)
	{
		base.SerializeQuery(xmlWriter);
		xmlWriter.WriteAttributeString("KeywordType", bool.TrueString);
		xmlWriter.WriteAttributeString("HiddenConstraints", KeywordQueryProperties.HiddenConstraints);
		xmlWriter.WriteEndElement();
	}

	internal override void DeserializeQuery(XmlTextReader xmlReader)
	{
		base.DeserializeQuery(xmlReader);
		KeywordQueryProperties.HiddenConstraints = xmlReader.GetAttribute("HiddenConstraints");
		if (string.IsNullOrEmpty(KeywordQueryProperties.HiddenConstraints))
		{
			SearchAdminUtils.LogQueryStringMsgToULS(ULSTraceLevel.Verbose, StringResourceManager.GetString(LocStringId.SearchAlert_MalformedSerializedQueryXml_Error), "HiddenConstraints");
		}
	}

	internal override void SetQueryAuditData()
	{
		AuditEvent(KeywordQueryProperties.HiddenConstraints);
	}

	internal override QueryProperties CreateQueryProperties()
	{
		return new KeywordQueryProperties();
	}

	internal override ISearchQueryServiceApplication CreateQueryProxy(string Application)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		return (ISearchQueryServiceApplication)new KeywordQueryInternal(Application);
	}

	internal override void PreQueryExecute()
	{
		base.PreQueryExecute();
		if (SelectProperties.Count == 0)
		{
			KeywordQueryProperties keywordQueryProperties = (KeywordQueryProperties)base.QueryProperties;
			keywordQueryProperties.SelectProperties = Configuration.Properties;
			if (object.Equals(keywordQueryProperties.SourceId, Source.LocalPeopleSourceId))
			{
				keywordQueryProperties.SelectProperties = Configuration.PeopleProperties;
			}
		}
	}
}
