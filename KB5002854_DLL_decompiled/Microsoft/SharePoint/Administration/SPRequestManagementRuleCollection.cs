using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Permissions;
using System.Threading;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("475DA79F-3E49-4EE4-80FA-FB828C5CBA5F")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPRequestManagementRuleCollection<T> : SPPersistedObject, IEnumerable<T>, IEnumerable, ISerializable where T : SPRequestManagementRule
{
	[Persisted]
	private string m_BinaryRuleData = string.Empty;

	private Dictionary<string, T> m_Rules = new Dictionary<string, T>();

	private static SafeSerialization.ExplicitReferenceSerializationBinder<Dictionary<string, T>> s_serialiazationBinder;

	private SerializationBinder _Binder
	{
		get
		{
			if (s_serialiazationBinder == null)
			{
				Type type = m_Rules.GetType();
				SafeSerialization.ExplicitReferenceSerializationBinder<Dictionary<string, T>> value = new SafeSerialization.ExplicitReferenceSerializationBinder<Dictionary<string, T>>($"Dictionary<string, {type.ToString()}>", new Type[1] { type });
				Interlocked.CompareExchange(ref s_serialiazationBinder, value, null);
			}
			return s_serialiazationBinder;
		}
	}

	public int Count => m_Rules.Count;

	public T this[string name] => m_Rules[SPRequestManagementRule.GetRuleName(name)];

	public SPRequestManagementRuleCollection()
	{
	}

	public SPRequestManagementRuleCollection(string name, SPRequestManagementSettings parent)
		: base(name, parent)
	{
	}

	public override void Update()
	{
		BinaryFormatter binaryFormatter = new BinaryFormatter(null, new StreamingContext(StreamingContextStates.Persistence));
		using (MemoryStream memoryStream = new MemoryStream())
		{
			binaryFormatter.Serialize(memoryStream, m_Rules);
			m_BinaryRuleData = Convert.ToBase64String(memoryStream.ToArray());
		}
		base.Update();
	}

	protected override void OnDeserialization()
	{
		base.OnDeserialization();
		if (string.IsNullOrEmpty(m_BinaryRuleData))
		{
			return;
		}
		byte[] buffer = Convert.FromBase64String(m_BinaryRuleData);
		try
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			binaryFormatter.Binder = _Binder;
			using MemoryStream serializationStream = new MemoryStream(buffer);
			m_Rules = binaryFormatter.Deserialize(serializationStream) as Dictionary<string, T>;
		}
		catch (SerializationException)
		{
		}
		buffer = null;
	}

	public void Add(T rule)
	{
		Guid id = base.Id;
		rule.ParentId = id;
		m_Rules[SPRequestManagementRule.GetRuleName(rule.Name)] = rule;
	}

	public void Remove(T rule)
	{
		Remove(rule.Name);
	}

	public void Remove(string name)
	{
		m_Rules.Remove(SPRequestManagementRule.GetRuleName(name));
	}

	public void Clear()
	{
		m_Rules.Clear();
	}

	public bool Contains(T rule)
	{
		return Contains(rule.Name);
	}

	public bool Contains(string name)
	{
		return m_Rules.ContainsKey(SPRequestManagementRule.GetRuleName(name));
	}

	public IEnumerator<T> GetEnumerator()
	{
		return m_Rules.Values.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return m_Rules.Values.GetEnumerator();
	}
}
