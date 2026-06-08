using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020013D4 RID: 5076
	internal class SPWebApplicationFeatureEnumerator : SPFeatureEnumeratorBase, IEnumerator<SPFeature>, IDisposable, IEnumerator
	{
		// Token: 0x0600CAEF RID: 51951 RVA: 0x00514CD4 File Offset: 0x00512ED4
		internal SPWebApplicationFeatureEnumerator(GetFeaturesState state, SPWebApplication webApp)
		{
			if (state == null)
			{
				throw new ArgumentNullException("state");
			}
			if (null == webApp)
			{
				throw new ArgumentNullException("webApp");
			}
			this.m_state = state;
			this.m_webApp = webApp;
			SPContentDatabaseCollection contentDatabases = this.m_webApp.ContentDatabases;
			if (contentDatabases != null)
			{
				this.m_contentDBEnumerator = ((IEnumerable)contentDatabases).GetEnumerator();
			}
			((IEnumerator)this).Reset();
		}

		// Token: 0x0600CAF0 RID: 51952 RVA: 0x00514D3C File Offset: 0x00512F3C
		bool IEnumerator.MoveNext()
		{
			this.m_feature = null;
			IL_01C6:
			while (this.m_feature == null)
			{
				if (SPFeatureScope.WebApplication == this.m_state.FeatureScope)
				{
					if (null == this.m_webApp)
					{
						return false;
					}
					if (this.m_features == null)
					{
						this.m_features = base.ReorderForUpgrade(this.m_webApp.Features);
					}
					if (this.m_features != null && this.m_features.Count > 0)
					{
						if (this.m_state.FilterOnId)
						{
							this.m_feature = base.FindFeatureById(this.m_features, this.m_state.FeatureId);
							this.m_feature = base.FilterFeature(this.m_feature, this.m_state);
							this.m_webApp = null;
						}
						else
						{
							if (this.m_featuresEnumerator == null)
							{
								this.m_featuresEnumerator = this.m_features.GetEnumerator();
							}
							if (this.m_featuresEnumerator != null)
							{
								while (this.m_featuresEnumerator.MoveNext())
								{
									this.m_feature = (SPFeature)this.m_featuresEnumerator.Current;
									this.m_feature = base.FilterFeature(this.m_feature, this.m_state);
									if (this.m_feature != null)
									{
										goto IL_01C6;
									}
								}
								this.m_webApp = null;
							}
						}
					}
					else
					{
						this.m_webApp = null;
					}
				}
				else
				{
					if (this.m_reader == null)
					{
						if (this.m_contentDBEnumerator != null && this.m_contentDBEnumerator.MoveNext())
						{
							this.m_contentDB = (SPContentDatabase)this.m_contentDBEnumerator.Current;
							this.m_reader = base.GetNextRowset(this.m_state, this.m_contentDB, null, null, -1L);
						}
						if (this.m_reader == null)
						{
							return false;
						}
					}
					this.m_feature = base.GetNextFeatureFromRowset(this.m_state, this.m_reader, null);
					if (this.m_feature == null)
					{
						this.m_reader.Close();
						this.m_reader = null;
					}
				}
			}
			return true;
		}

		// Token: 0x17003D5A RID: 15706
		// (get) Token: 0x0600CAF1 RID: 51953 RVA: 0x00514F1B File Offset: 0x0051311B
		SPFeature IEnumerator<SPFeature>.Current
		{
			get
			{
				return this.m_feature;
			}
		}

		// Token: 0x17003D5B RID: 15707
		// (get) Token: 0x0600CAF2 RID: 51954 RVA: 0x00514F23 File Offset: 0x00513123
		object IEnumerator.Current
		{
			get
			{
				return this.m_feature;
			}
		}

		// Token: 0x0600CAF3 RID: 51955 RVA: 0x00514F2B File Offset: 0x0051312B
		void IEnumerator.Reset()
		{
			this.m_feature = null;
			this.m_contentDBEnumerator.Reset();
			if (this.m_reader != null)
			{
				this.m_reader.Close();
				this.m_reader = null;
			}
		}

		// Token: 0x0600CAF4 RID: 51956 RVA: 0x00514F59 File Offset: 0x00513159
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		void IDisposable.Dispose()
		{
			if (this.m_reader != null)
			{
				this.m_reader.Close();
				this.m_reader = null;
			}
			base.Dispose();
		}

		// Token: 0x040082DB RID: 33499
		private SPChunkedDataReader m_reader;

		// Token: 0x040082DC RID: 33500
		private IList<SPFeature> m_features;

		// Token: 0x040082DD RID: 33501
		private IEnumerator m_contentDBEnumerator;

		// Token: 0x040082DE RID: 33502
		private IEnumerator m_featuresEnumerator;

		// Token: 0x040082DF RID: 33503
		private SPContentDatabase m_contentDB;
	}
}
