using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200305C RID: 12380
	internal class EquatableCollection<T> : List<T>
	{
		// Token: 0x17009A0E RID: 39438
		// (get) Token: 0x0601DF2B RID: 122667 RVA: 0x00A568FF File Offset: 0x00A54AFF
		internal SPLog Log
		{
			get
			{
				return this.m_log;
			}
		}

		// Token: 0x17009A0F RID: 39439
		// (get) Token: 0x0601DF2C RID: 122668 RVA: 0x00A56907 File Offset: 0x00A54B07
		internal string Path
		{
			get
			{
				return this.m_path;
			}
		}

		// Token: 0x17009A10 RID: 39440
		// (get) Token: 0x0601DF2D RID: 122669 RVA: 0x00A5690F File Offset: 0x00A54B0F
		internal object Owner
		{
			get
			{
				return this.m_owner;
			}
		}

		// Token: 0x17009A11 RID: 39441
		// (get) Token: 0x0601DF2E RID: 122670 RVA: 0x00A56917 File Offset: 0x00A54B17
		internal Schema Schema
		{
			get
			{
				return this.m_owner as Schema;
			}
		}

		// Token: 0x0601DF2F RID: 122671 RVA: 0x00A56924 File Offset: 0x00A54B24
		public EquatableCollection(Schema sch)
		{
			this.m_owner = sch;
			this.m_log = sch.Log;
			this.m_path = sch.FullName;
		}

		// Token: 0x0601DF30 RID: 122672 RVA: 0x00A5694C File Offset: 0x00A54B4C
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
			EquatableCollection<T> equatableCollection = obj as EquatableCollection<T>;
			foreach (T t in this)
			{
				if (!equatableCollection.Contains(t) && this.Schema.Set != Schema.SetType.Super)
				{
					flag = false;
					this.Log.Fail("{2}.[{1}] MISSING {0}", new object[]
					{
						typeof(T).Name,
						t,
						equatableCollection.Path
					});
				}
			}
			foreach (T t2 in equatableCollection)
			{
				if (!base.Contains(t2) && this.Schema.Set != Schema.SetType.Sub)
				{
					flag = false;
					this.Log.Fail("{2}.[{1}] EXTRA {0}", new object[]
					{
						typeof(T).Name,
						t2,
						equatableCollection.Path
					});
				}
			}
			return flag;
		}

		// Token: 0x0601DF31 RID: 122673 RVA: 0x00A56AA8 File Offset: 0x00A54CA8
		public override int GetHashCode()
		{
			throw new NotImplementedException();
		}

		// Token: 0x0401907F RID: 102527
		private object m_owner;

		// Token: 0x04019080 RID: 102528
		private SPLog m_log;

		// Token: 0x04019081 RID: 102529
		private string m_path;
	}
}
