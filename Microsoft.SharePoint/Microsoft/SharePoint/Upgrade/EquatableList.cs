using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200305B RID: 12379
	internal class EquatableList<T> : List<T>
	{
		// Token: 0x17009A0A RID: 39434
		// (get) Token: 0x0601DF24 RID: 122660 RVA: 0x00A56604 File Offset: 0x00A54804
		internal SPLog Log
		{
			get
			{
				return this.m_log;
			}
		}

		// Token: 0x17009A0B RID: 39435
		// (get) Token: 0x0601DF25 RID: 122661 RVA: 0x00A5660C File Offset: 0x00A5480C
		internal string Path
		{
			get
			{
				return this.m_path;
			}
		}

		// Token: 0x17009A0C RID: 39436
		// (get) Token: 0x0601DF26 RID: 122662 RVA: 0x00A56614 File Offset: 0x00A54814
		internal object Owner
		{
			get
			{
				return this.m_owner;
			}
		}

		// Token: 0x17009A0D RID: 39437
		// (get) Token: 0x0601DF27 RID: 122663 RVA: 0x00A5661C File Offset: 0x00A5481C
		internal Schema Schema
		{
			get
			{
				return this.m_owner as Schema;
			}
		}

		// Token: 0x0601DF28 RID: 122664 RVA: 0x00A56629 File Offset: 0x00A54829
		public EquatableList(Schema sch)
		{
			this.m_owner = sch;
			this.m_log = sch.Log;
			this.m_path = sch.FullName;
		}

		// Token: 0x0601DF29 RID: 122665 RVA: 0x00A56650 File Offset: 0x00A54850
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
			EquatableList<T> equatableList = obj as EquatableList<T>;
			int num = Math.Min(base.Count, equatableList.Count);
			for (int i = 0; i < num; i++)
			{
				T t = base[i];
				T t2 = equatableList[i];
				if (t != null || t2 != null)
				{
					if (t == null)
					{
						flag = false;
						this.Log.Fail("{2}.[{1}] NON NULL {0}", new object[]
						{
							typeof(T).Name,
							t2,
							equatableList.Path
						});
					}
					else if (t2 == null)
					{
						flag = false;
						this.Log.Fail("{2}.[{1}] NON NULL {0}", new object[]
						{
							typeof(T).Name,
							t,
							equatableList.Path
						});
					}
					else if (!t.Equals(t2))
					{
						flag = false;
						this.Log.Fail("{2}.[{1}] NON EQUAL {0}", new object[]
						{
							typeof(T).Name,
							t2,
							equatableList.Path
						});
					}
				}
			}
			foreach (T t3 in this)
			{
				if (!equatableList.Contains(t3) && this.Schema.Set != Schema.SetType.Super)
				{
					flag = false;
					this.Log.Fail("{2}.[{1}] MISSING {0}", new object[]
					{
						typeof(T).Name,
						t3,
						equatableList.Path
					});
				}
			}
			foreach (T t4 in equatableList)
			{
				if (!base.Contains(t4) && this.Schema.Set != Schema.SetType.Sub)
				{
					flag = false;
					this.Log.Fail("{2}.[{1}] EXTRA {0}", new object[]
					{
						typeof(T).Name,
						t4,
						equatableList.Path
					});
				}
			}
			return flag;
		}

		// Token: 0x0601DF2A RID: 122666 RVA: 0x00A568F8 File Offset: 0x00A54AF8
		public override int GetHashCode()
		{
			throw new NotImplementedException();
		}

		// Token: 0x0401907C RID: 102524
		private object m_owner;

		// Token: 0x0401907D RID: 102525
		private SPLog m_log;

		// Token: 0x0401907E RID: 102526
		private string m_path;
	}
}
