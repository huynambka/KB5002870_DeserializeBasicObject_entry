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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000AF5 RID: 2805
	[Guid("475DA79F-3E49-4EE4-80FA-FB828C5CBA5F")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPRequestManagementRuleCollection<T> : SPPersistedObject, IEnumerable<T>, IEnumerable, ISerializable where T : SPRequestManagementRule
	{
		// Token: 0x1700232E RID: 9006
		// (get) Token: 0x060078C4 RID: 30916 RVA: 0x0037E9C4 File Offset: 0x0037CBC4
		private SerializationBinder _Binder
		{
			get
			{
				if (SPRequestManagementRuleCollection<T>.s_serialiazationBinder == null)
				{
					Type type = this.m_Rules.GetType();
					SafeSerialization.ExplicitReferenceSerializationBinder<Dictionary<string, T>> explicitReferenceSerializationBinder = new SafeSerialization.ExplicitReferenceSerializationBinder<Dictionary<string, T>>(string.Format("Dictionary<string, {0}>", type.ToString()), new Type[] { type }, null);
					Interlocked.CompareExchange<SafeSerialization.ExplicitReferenceSerializationBinder<Dictionary<string, T>>>(ref SPRequestManagementRuleCollection<T>.s_serialiazationBinder, explicitReferenceSerializationBinder, null);
				}
				return SPRequestManagementRuleCollection<T>.s_serialiazationBinder;
			}
		}

		// Token: 0x1700232F RID: 9007
		// (get) Token: 0x060078C5 RID: 30917 RVA: 0x0037EA19 File Offset: 0x0037CC19
		public int Count
		{
			get
			{
				return this.m_Rules.Count;
			}
		}

		// Token: 0x060078C6 RID: 30918 RVA: 0x0037EA26 File Offset: 0x0037CC26
		public SPRequestManagementRuleCollection()
		{
		}

		// Token: 0x060078C7 RID: 30919 RVA: 0x0037EA44 File Offset: 0x0037CC44
		public SPRequestManagementRuleCollection(string name, SPRequestManagementSettings parent)
			: base(name, parent)
		{
		}

		// Token: 0x060078C8 RID: 30920 RVA: 0x0037EA64 File Offset: 0x0037CC64
		public override void Update()
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter(null, new StreamingContext(StreamingContextStates.Persistence));
			using (MemoryStream memoryStream = new MemoryStream())
			{
				binaryFormatter.Serialize(memoryStream, this.m_Rules);
				this.m_BinaryRuleData = Convert.ToBase64String(memoryStream.ToArray());
			}
			base.Update();
		}

		// Token: 0x060078C9 RID: 30921 RVA: 0x0037EAC4 File Offset: 0x0037CCC4
		protected override void OnDeserialization()
		{
			base.OnDeserialization();
			if (!string.IsNullOrEmpty(this.m_BinaryRuleData))
			{
				byte[] array = Convert.FromBase64String(this.m_BinaryRuleData);
				try
				{
					BinaryFormatter binaryFormatter = new BinaryFormatter();
					binaryFormatter.Binder = this._Binder;
					using (MemoryStream memoryStream = new MemoryStream(array))
					{
						this.m_Rules = binaryFormatter.Deserialize(memoryStream) as Dictionary<string, T>;
					}
				}
				catch (SerializationException)
				{
				}
			}
		}

		// Token: 0x17002330 RID: 9008
		public T this[string name]
		{
			get
			{
				return this.m_Rules[SPRequestManagementRule.GetRuleName(name)];
			}
		}

		// Token: 0x060078CB RID: 30923 RVA: 0x0037EB5F File Offset: 0x0037CD5F
		public void Add(T rule)
		{
			rule.ParentId = base.Id;
			this.m_Rules[SPRequestManagementRule.GetRuleName(rule.Name)] = rule;
		}

		// Token: 0x060078CC RID: 30924 RVA: 0x0037EB92 File Offset: 0x0037CD92
		public void Remove(T rule)
		{
			this.Remove(rule.Name);
		}

		// Token: 0x060078CD RID: 30925 RVA: 0x0037EBA7 File Offset: 0x0037CDA7
		public void Remove(string name)
		{
			this.m_Rules.Remove(SPRequestManagementRule.GetRuleName(name));
		}

		// Token: 0x060078CE RID: 30926 RVA: 0x0037EBBB File Offset: 0x0037CDBB
		public void Clear()
		{
			this.m_Rules.Clear();
		}

		// Token: 0x060078CF RID: 30927 RVA: 0x0037EBC8 File Offset: 0x0037CDC8
		public bool Contains(T rule)
		{
			return this.Contains(rule.Name);
		}

		// Token: 0x060078D0 RID: 30928 RVA: 0x0037EBDD File Offset: 0x0037CDDD
		public bool Contains(string name)
		{
			return this.m_Rules.ContainsKey(SPRequestManagementRule.GetRuleName(name));
		}

		// Token: 0x060078D1 RID: 30929 RVA: 0x0037EBF0 File Offset: 0x0037CDF0
		public IEnumerator<T> GetEnumerator()
		{
			return this.m_Rules.Values.GetEnumerator();
		}

		// Token: 0x060078D2 RID: 30930 RVA: 0x0037EC07 File Offset: 0x0037CE07
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.m_Rules.Values.GetEnumerator();
		}

		// Token: 0x0400449A RID: 17562
		[Persisted]
		private string m_BinaryRuleData = string.Empty;

		// Token: 0x0400449B RID: 17563
		private Dictionary<string, T> m_Rules = new Dictionary<string, T>();

		// Token: 0x0400449C RID: 17564
		private static SafeSerialization.ExplicitReferenceSerializationBinder<Dictionary<string, T>> s_serialiazationBinder;
	}
}
