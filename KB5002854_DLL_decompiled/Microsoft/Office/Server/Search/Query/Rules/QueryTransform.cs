using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query.Rules;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[KnownType("GetQueryTransformPropertiesKnownTypes")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class QueryTransform
{
	internal enum QueryLanguage
	{
		KeywordQueryLanguage,
		FastQueryLanguage
	}

	private const int QueryTemplateMaxLength = 2048;

	private QueryAction _Parent;

	private QueryTransformProperties _OverrideProperties;

	[DataMember]
	private string _QueryTemplate;

	[DataMember]
	private Guid? _SourceId;

	internal QueryRule ParentRule { get; set; }

	[DataMember]
	private bool _IsReadOnly { get; set; }

	[DataMember]
	public Guid Id { get; internal set; }

	[DataMember]
	internal bool IsSystem { get; set; }

	[DataMember]
	internal QueryTransformParentType ParentType { get; set; }

	[DataMember]
	internal Guid? ParentId { get; set; }

	[DataMember]
	internal Guid? OwnerId { get; set; }

	[DataMember]
	public QueryPropertyExpressionCollection QueryPropertyExpressions { get; private set; }

	public Guid? SourceId
	{
		get
		{
			return _SourceId;
		}
		set
		{
			OnPreChange();
			_SourceId = value;
			OnAfterChange();
		}
	}

	public QueryTransformProperties OverrideProperties
	{
		get
		{
			return _OverrideProperties;
		}
		set
		{
			OnPreChange();
			_OverrideProperties = value;
			OnAfterChange();
		}
	}

	[DataMember]
	internal IDictionary<string, object> OverridePropertiesForSeralization
	{
		get
		{
			if (_OverrideProperties != null)
			{
				return _OverrideProperties.GetDictionaryForSerialization();
			}
			return null;
		}
		set
		{
			if (value == null)
			{
				return;
			}
			_OverrideProperties = new QueryTransformProperties();
			foreach (KeyValuePair<string, object> item in value)
			{
				_OverrideProperties.InternalSet(item.Key, item.Value);
			}
		}
	}

	public string QueryTemplate
	{
		get
		{
			return _QueryTemplate;
		}
		set
		{
			OnPreChange();
			DataVerification.ThrowIfInvalidString(value, "value", StringRestrictions.MustNotBeTooLong, 2048);
			_QueryTemplate = value;
			OnAfterChange();
		}
	}

	public Dictionary<string, bool> QueryTemplateParameters
	{
		get
		{
			Dictionary<string, bool> result = new Dictionary<string, bool>();
			if (!string.IsNullOrEmpty(_QueryTemplate))
			{
				return QueryTemplateHelper.GetTemplateParameters(_QueryTemplate);
			}
			return result;
		}
	}

	public bool IsReadOnly
	{
		get
		{
			if (ParentRule != null)
			{
				return ParentRule.IsReadOnly;
			}
			return _IsReadOnly;
		}
		internal set
		{
			_IsReadOnly = value;
		}
	}

	internal QueryAction Parent
	{
		get
		{
			return _Parent;
		}
		set
		{
			_Parent = value;
			if (_Parent != null)
			{
				ParentRule = Parent.Parent;
			}
		}
	}

	internal QueryTransform(QueryAction parent)
	{
		Parent = parent;
		if (ParentRule != null)
		{
			_IsReadOnly = ParentRule.IsReadOnly;
		}
		Id = Guid.NewGuid();
		QueryPropertyExpressions = new QueryPropertyExpressionCollection(this);
	}

	internal QueryTransform(bool isReadOnlly, Guid id, string queryTemplate)
	{
		_IsReadOnly = isReadOnlly;
		Id = id;
		_QueryTemplate = queryTemplate;
		QueryPropertyExpressions = new QueryPropertyExpressionCollection(this);
	}

	internal QueryTransform(QueryTransform source, QueryAction parent)
	{
		Parent = parent;
		if (ParentRule != null)
		{
			_IsReadOnly = ParentRule.IsReadOnly;
		}
		Id = Guid.NewGuid();
		_QueryTemplate = source._QueryTemplate;
		_SourceId = source._SourceId;
		OverridePropertiesForSeralization = source.OverridePropertiesForSeralization;
		ParentType = QueryTransformParentType.Action;
		QueryPropertyExpressions = source.QueryPropertyExpressions.Copy(this);
	}

	internal QueryTransform(QueryTransform source, Source parent)
	{
		Id = Guid.NewGuid();
		_QueryTemplate = source._QueryTemplate;
		_SourceId = source._SourceId;
		OverridePropertiesForSeralization = source.OverridePropertiesForSeralization;
		ParentType = QueryTransformParentType.Source;
		QueryPropertyExpressions = source.QueryPropertyExpressions.Copy(this);
	}

	internal QueryTransform Copy(QueryAction targetParent)
	{
		return new QueryTransform(this, targetParent);
	}

	internal QueryTransform Copy(Source targetParent)
	{
		return new QueryTransform(this, targetParent);
	}

	internal QueryTransform(QueryAction parent, Guid id, Guid? sourceId, string queryTemplate)
	{
		Parent = parent;
		if (ParentRule != null)
		{
			_IsReadOnly = ParentRule.IsReadOnly;
		}
		Id = id;
		_SourceId = sourceId;
		_QueryTemplate = queryTemplate;
		QueryPropertyExpressions = new QueryPropertyExpressionCollection(this);
	}

	public QueryTransform(QueryTransformProperties overrideProperties, string queryTemplate)
	{
		Id = Guid.NewGuid();
		_OverrideProperties = overrideProperties;
		_QueryTemplate = queryTemplate;
		QueryPropertyExpressions = new QueryPropertyExpressionCollection(this);
	}

	public QueryPropertyExpression CreateQueryPropertyExpression(string propertyName, string expression, Dictionary<string, Type> inputParameters)
	{
		if (propertyName == null)
		{
			throw new ArgumentException("Argument cannot be null", "propertyName");
		}
		if (expression == null)
		{
			throw new ArgumentException("Argument cannot be null", "expression");
		}
		OnPreChange();
		QueryPropertyExpression queryPropertyExpression = new QueryPropertyExpression(this, Guid.NewGuid(), propertyName, expression, inputParameters);
		queryPropertyExpression.Validate();
		QueryPropertyExpressions.Add(queryPropertyExpression);
		OnAfterChange();
		return queryPropertyExpression;
	}

	internal static QueryLanguage GetQueryLanguage()
	{
		return QueryLanguage.KeywordQueryLanguage;
	}

	internal static string SeralizeQueryProperties(QueryTransformProperties properties)
	{
		DataContractSerializer dataContractSerializer = new DataContractSerializer(properties.GetDictionaryForSerialization().GetType(), PropertyBag.GetExplicitKnownTypes());
		using MemoryStream memoryStream = new MemoryStream();
		dataContractSerializer.WriteObject(memoryStream, properties.GetDictionaryForSerialization());
		byte[] array = new byte[memoryStream.Length];
		Array.Copy(memoryStream.GetBuffer(), array, array.Length);
		return Encoding.UTF8.GetString(array);
	}

	internal void DeSeralizeQueryProperties(string properties)
	{
		if (string.IsNullOrEmpty(properties))
		{
			return;
		}
		using StringReader input = new StringReader(properties);
		XmlReader xmlReader = null;
		try
		{
			xmlReader = XmlReader.Create(input);
			DataContractSerializer dataContractSerializer = new DataContractSerializer(typeof(IDictionary<string, object>), PropertyBag.GetExplicitKnownTypes());
			OverridePropertiesForSeralization = (IDictionary<string, object>)dataContractSerializer.ReadObject(xmlReader, verifyObjectName: true);
		}
		finally
		{
			xmlReader?.Close();
		}
	}

	internal static IEnumerable<Type> GetQueryTransformPropertiesKnownTypes()
	{
		return PropertyBag.GetExplicitKnownTypes();
	}

	internal void OnPreChange()
	{
		if (ParentRule != null)
		{
			ParentRule.OnPreChange(GetType().Name);
		}
		else
		{
			DataVerification.ThrowIfReadOnly(IsReadOnly, GetType().Name);
		}
	}

	internal void OnAfterChange()
	{
		if (ParentRule != null)
		{
			ParentRule.OnAfterChange();
		}
	}

	public override string ToString()
	{
		return $"QueryTransform: Id={Id}, QueryTemplate={_QueryTemplate}, SourceId={_SourceId}. ";
	}
}
