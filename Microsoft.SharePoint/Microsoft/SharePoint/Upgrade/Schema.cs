using System;
using System.Globalization;
using System.Reflection;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003045 RID: 12357
	internal abstract class Schema
	{
		// Token: 0x170099C9 RID: 39369
		// (get) Token: 0x0601DE94 RID: 122516 RVA: 0x00A52228 File Offset: 0x00A50428
		public SPLog Log
		{
			get
			{
				if (this.m_log == null)
				{
					this.m_log = SPLog.GetInstance(base.GetType().Name);
				}
				return this.m_log;
			}
		}

		// Token: 0x170099CA RID: 39370
		// (get) Token: 0x0601DE95 RID: 122517 RVA: 0x00A52250 File Offset: 0x00A50450
		private EquatableDictionary<string, PropertyInfo> Properties
		{
			get
			{
				if (this.m_dictProperties == null)
				{
					this.m_dictProperties = new EquatableDictionary<string, PropertyInfo>(this);
					BindingFlags bindingFlags = BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
					PropertyInfo[] properties = base.GetType().GetProperties(bindingFlags);
					foreach (PropertyInfo propertyInfo in properties)
					{
						if (Attribute.GetCustomAttribute(propertyInfo, typeof(Schema.PropertyAttribute), true) != null)
						{
							this.m_dictProperties.Add(propertyInfo.Name, propertyInfo);
						}
					}
				}
				return this.m_dictProperties;
			}
		}

		// Token: 0x170099CB RID: 39371
		// (get) Token: 0x0601DE96 RID: 122518 RVA: 0x00A522C5 File Offset: 0x00A504C5
		public virtual string Name
		{
			get
			{
				return this.m_strName;
			}
		}

		// Token: 0x170099CC RID: 39372
		// (get) Token: 0x0601DE97 RID: 122519 RVA: 0x00A522D0 File Offset: 0x00A504D0
		public virtual string FullName
		{
			get
			{
				if (this.m_strFullName == null)
				{
					string text = ((this.m_schParent != null) ? (this.m_schParent.FullName + ".") : string.Empty);
					this.m_strFullName = string.Format(CultureInfo.InvariantCulture, "{0}[{1}]", new object[] { text, this.Name });
				}
				return this.m_strFullName;
			}
		}

		// Token: 0x170099CD RID: 39373
		// (get) Token: 0x0601DE98 RID: 122520 RVA: 0x00A5233A File Offset: 0x00A5053A
		// (set) Token: 0x0601DE99 RID: 122521 RVA: 0x00A52342 File Offset: 0x00A50542
		public Schema.SetType Set
		{
			get
			{
				return this.m_set;
			}
			set
			{
				this.m_set = value;
			}
		}

		// Token: 0x0601DE9A RID: 122522 RVA: 0x00A5234B File Offset: 0x00A5054B
		public Schema(string strName)
			: this(strName, null)
		{
		}

		// Token: 0x0601DE9B RID: 122523 RVA: 0x00A52355 File Offset: 0x00A50555
		public Schema(string strName, Schema sch)
		{
			this.m_strName = strName;
			this.m_schParent = sch;
		}

		// Token: 0x0601DE9C RID: 122524 RVA: 0x00A5236B File Offset: 0x00A5056B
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
			return this.Properties.Equals((obj as Schema).Properties);
		}

		// Token: 0x0601DE9D RID: 122525 RVA: 0x00A523A1 File Offset: 0x00A505A1
		public override int GetHashCode()
		{
			throw new NotImplementedException();
		}

		// Token: 0x04019036 RID: 102454
		private SPLog m_log;

		// Token: 0x04019037 RID: 102455
		protected Schema m_schParent;

		// Token: 0x04019038 RID: 102456
		protected string m_strName;

		// Token: 0x04019039 RID: 102457
		private string m_strFullName;

		// Token: 0x0401903A RID: 102458
		private EquatableDictionary<string, PropertyInfo> m_dictProperties;

		// Token: 0x0401903B RID: 102459
		private Schema.SetType m_set;

		// Token: 0x02003046 RID: 12358
		[AttributeUsage(AttributeTargets.Property)]
		public sealed class PropertyAttribute : Attribute
		{
		}

		// Token: 0x02003047 RID: 12359
		public enum SetType
		{
			// Token: 0x0401903D RID: 102461
			Same,
			// Token: 0x0401903E RID: 102462
			Super,
			// Token: 0x0401903F RID: 102463
			Sub
		}
	}
}
