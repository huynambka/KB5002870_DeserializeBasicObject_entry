using System;
using System.Collections.Generic;
using System.Reflection;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200305D RID: 12381
	internal class EquatableDictionary<K, V> : Dictionary<K, V>
	{
		// Token: 0x17009A12 RID: 39442
		// (get) Token: 0x0601DF32 RID: 122674 RVA: 0x00A56AAF File Offset: 0x00A54CAF
		internal SPLog Log
		{
			get
			{
				return this.m_log;
			}
		}

		// Token: 0x17009A13 RID: 39443
		// (get) Token: 0x0601DF33 RID: 122675 RVA: 0x00A56AB7 File Offset: 0x00A54CB7
		internal string Path
		{
			get
			{
				return this.m_path;
			}
		}

		// Token: 0x17009A14 RID: 39444
		// (get) Token: 0x0601DF34 RID: 122676 RVA: 0x00A56ABF File Offset: 0x00A54CBF
		internal object Owner
		{
			get
			{
				return this.m_owner;
			}
		}

		// Token: 0x17009A15 RID: 39445
		// (get) Token: 0x0601DF35 RID: 122677 RVA: 0x00A56AC7 File Offset: 0x00A54CC7
		internal Schema Schema
		{
			get
			{
				return this.m_owner as Schema;
			}
		}

		// Token: 0x0601DF36 RID: 122678 RVA: 0x00A56AD4 File Offset: 0x00A54CD4
		public EquatableDictionary(Schema sch)
		{
			this.m_owner = sch;
			this.m_log = sch.Log;
			this.m_path = sch.FullName;
		}

		// Token: 0x0601DF37 RID: 122679 RVA: 0x00A56AFC File Offset: 0x00A54CFC
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			if (!obj.GetType().Equals(base.GetType()))
			{
				throw new ArgumentException();
			}
			bool flag = true;
			EquatableDictionary<K, V> equatableDictionary = obj as EquatableDictionary<K, V>;
			foreach (KeyValuePair<K, V> keyValuePair in this)
			{
				if (!equatableDictionary.ContainsKey(keyValuePair.Key) && this.Schema.Set != Schema.SetType.Super)
				{
					flag = false;
					this.Log.Fail("{2}.[{1}] MISSING {0}", new object[]
					{
						typeof(V).Name,
						keyValuePair.Key,
						equatableDictionary.Path
					});
				}
			}
			foreach (KeyValuePair<K, V> keyValuePair2 in equatableDictionary)
			{
				if (!base.ContainsKey(keyValuePair2.Key) && this.Schema.Set != Schema.SetType.Sub)
				{
					flag = false;
					this.Log.Fail("{2}.[{1}] EXTRA {0}", new object[]
					{
						typeof(V).Name,
						keyValuePair2.Key,
						equatableDictionary.Path
					});
				}
			}
			foreach (KeyValuePair<K, V> keyValuePair3 in this)
			{
				if (equatableDictionary.ContainsKey(keyValuePair3.Key))
				{
					object obj2 = keyValuePair3.Value;
					object obj3 = equatableDictionary[keyValuePair3.Key];
					if (typeof(V) == typeof(PropertyInfo))
					{
						if (obj2 != null)
						{
							obj2 = (obj2 as PropertyInfo).GetValue(this.Owner, null);
						}
						if (obj3 != null)
						{
							obj3 = (obj3 as PropertyInfo).GetValue(equatableDictionary.Owner, null);
						}
					}
					if (obj2 != null || obj3 != null)
					{
						if (obj2 == null)
						{
							flag = false;
							if (typeof(V) == typeof(PropertyInfo))
							{
								this.Log.Fail("{1} NON NULL Property {0}", new object[] { keyValuePair3.Key, equatableDictionary.Path });
							}
							else
							{
								this.Log.Fail("{2}.[{1}] NON NULL {0}", new object[]
								{
									typeof(V).Name,
									keyValuePair3.Key,
									equatableDictionary.Path
								});
							}
						}
						else if (obj3 == null)
						{
							flag = false;
							if (typeof(V) == typeof(PropertyInfo))
							{
								this.Log.Fail("{1} NULL Property {0}", new object[] { keyValuePair3.Key, equatableDictionary.Path });
							}
							else
							{
								this.Log.Fail("{2}.[{1}] NULL {0}", new object[]
								{
									typeof(V).Name,
									keyValuePair3.Key,
									equatableDictionary.Path
								});
							}
						}
						else
						{
							if (!obj2.GetType().Equals(obj3.GetType()))
							{
								throw new ArgumentException();
							}
							if (obj2 is string && obj3 is string && typeof(V) == typeof(PropertyInfo) && keyValuePair3.Key as string == "ColumnDefault")
							{
								obj2 = (obj2 as string).Replace("(", string.Empty);
								obj2 = (obj2 as string).Replace(")", string.Empty);
								obj2 = (obj2 as string).Replace(" ", string.Empty);
								obj3 = (obj3 as string).Replace("(", string.Empty);
								obj3 = (obj3 as string).Replace(")", string.Empty);
								obj3 = (obj3 as string).Replace(" ", string.Empty);
							}
							if (!obj2.Equals(obj3))
							{
								flag = false;
								if (typeof(V) == typeof(PropertyInfo))
								{
									this.Log.Fail("{1} NON EQUAL Property {0}", new object[] { keyValuePair3.Key, equatableDictionary.Path });
								}
								else
								{
									this.Log.Fail("{2}.[{1}] NON EQUAL {0}", new object[]
									{
										typeof(V).Name,
										keyValuePair3.Key,
										equatableDictionary.Path
									});
								}
							}
						}
					}
				}
			}
			return flag;
		}

		// Token: 0x0601DF38 RID: 122680 RVA: 0x00A57058 File Offset: 0x00A55258
		public override int GetHashCode()
		{
			throw new NotImplementedException();
		}

		// Token: 0x04019082 RID: 102530
		private object m_owner;

		// Token: 0x04019083 RID: 102531
		private SPLog m_log;

		// Token: 0x04019084 RID: 102532
		private string m_path;
	}
}
