using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F5D RID: 8029
	[Serializable]
	internal class SPUserCodeFeatureCallOutContext : SPUserCodeRemoteExecutionContext
	{
		// Token: 0x17005FC0 RID: 24512
		// (get) Token: 0x06013DA2 RID: 81314 RVA: 0x007B12C0 File Offset: 0x007AF4C0
		// (set) Token: 0x06013DA3 RID: 81315 RVA: 0x007B12C8 File Offset: 0x007AF4C8
		public SPFeatureCallOutOperation Operation
		{
			get
			{
				return this.operation;
			}
			set
			{
				this.operation = value;
			}
		}

		// Token: 0x17005FC1 RID: 24513
		// (get) Token: 0x06013DA4 RID: 81316 RVA: 0x007B12D1 File Offset: 0x007AF4D1
		// (set) Token: 0x06013DA5 RID: 81317 RVA: 0x007B12D9 File Offset: 0x007AF4D9
		public Guid SiteId
		{
			get
			{
				return this.siteId;
			}
			set
			{
				this.siteId = value;
			}
		}

		// Token: 0x17005FC2 RID: 24514
		// (get) Token: 0x06013DA6 RID: 81318 RVA: 0x007B12E2 File Offset: 0x007AF4E2
		// (set) Token: 0x06013DA7 RID: 81319 RVA: 0x007B12EA File Offset: 0x007AF4EA
		public Guid WebId
		{
			get
			{
				return this.webId;
			}
			set
			{
				this.webId = value;
			}
		}

		// Token: 0x17005FC3 RID: 24515
		// (get) Token: 0x06013DA8 RID: 81320 RVA: 0x007B12F3 File Offset: 0x007AF4F3
		// (set) Token: 0x06013DA9 RID: 81321 RVA: 0x007B12FB File Offset: 0x007AF4FB
		public SPFeatureScope FeatureScope
		{
			get
			{
				return this.featureScope;
			}
			set
			{
				this.featureScope = value;
			}
		}

		// Token: 0x17005FC4 RID: 24516
		// (get) Token: 0x06013DAA RID: 81322 RVA: 0x007B1304 File Offset: 0x007AF504
		// (set) Token: 0x06013DAB RID: 81323 RVA: 0x007B130C File Offset: 0x007AF50C
		public Guid FeatureId
		{
			get
			{
				return this.featureId;
			}
			set
			{
				this.featureId = value;
			}
		}

		// Token: 0x17005FC5 RID: 24517
		// (get) Token: 0x06013DAC RID: 81324 RVA: 0x007B1315 File Offset: 0x007AF515
		// (set) Token: 0x06013DAD RID: 81325 RVA: 0x007B131D File Offset: 0x007AF51D
		public string CustomActionName
		{
			get
			{
				return this.customActionName;
			}
			set
			{
				this.customActionName = value;
			}
		}

		// Token: 0x06013DAE RID: 81326 RVA: 0x007B1328 File Offset: 0x007AF528
		public IDictionary<string, string> GetParameters()
		{
			if (this.parameters == null)
			{
				return null;
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>(this.parameters.Length);
			foreach (string[] array2 in this.parameters)
			{
				dictionary.Add(array2[0], array2[1]);
			}
			return dictionary;
		}

		// Token: 0x06013DAF RID: 81327 RVA: 0x007B1374 File Offset: 0x007AF574
		public void SetParameters(IDictionary<string, string> parametersDictionary)
		{
			if (parametersDictionary == null)
			{
				this.parameters = null;
				return;
			}
			this.parameters = new string[parametersDictionary.Count][];
			int num = 0;
			foreach (string text in parametersDictionary.Keys)
			{
				this.parameters[num] = new string[]
				{
					text,
					parametersDictionary[text]
				};
				num++;
			}
		}

		// Token: 0x0400CFB2 RID: 53170
		private SPFeatureCallOutOperation operation;

		// Token: 0x0400CFB3 RID: 53171
		private Guid siteId;

		// Token: 0x0400CFB4 RID: 53172
		private Guid webId;

		// Token: 0x0400CFB5 RID: 53173
		private SPFeatureScope featureScope;

		// Token: 0x0400CFB6 RID: 53174
		private Guid featureId;

		// Token: 0x0400CFB7 RID: 53175
		private string customActionName;

		// Token: 0x0400CFB8 RID: 53176
		private string[][] parameters;
	}
}
