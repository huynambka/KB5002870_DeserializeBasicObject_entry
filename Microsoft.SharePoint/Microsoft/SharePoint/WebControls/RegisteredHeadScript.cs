using System;
using System.Web.UI;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000D87 RID: 3463
	internal class RegisteredHeadScript
	{
		// Token: 0x17002CF1 RID: 11505
		// (get) Token: 0x06009591 RID: 38289 RVA: 0x0040258F File Offset: 0x0040078F
		internal Control Control
		{
			get
			{
				return this._control;
			}
		}

		// Token: 0x17002CF2 RID: 11506
		// (get) Token: 0x06009592 RID: 38290 RVA: 0x00402597 File Offset: 0x00400797
		internal Type Type
		{
			get
			{
				return this._type;
			}
		}

		// Token: 0x17002CF3 RID: 11507
		// (get) Token: 0x06009593 RID: 38291 RVA: 0x0040259F File Offset: 0x0040079F
		internal string Key
		{
			get
			{
				return this._key;
			}
		}

		// Token: 0x17002CF4 RID: 11508
		// (get) Token: 0x06009594 RID: 38292 RVA: 0x004025A7 File Offset: 0x004007A7
		internal string Script
		{
			get
			{
				return this._script;
			}
		}

		// Token: 0x17002CF5 RID: 11509
		// (get) Token: 0x06009595 RID: 38293 RVA: 0x004025AF File Offset: 0x004007AF
		internal bool AddScriptTags
		{
			get
			{
				return this._addScriptTags;
			}
		}

		// Token: 0x17002CF6 RID: 11510
		// (get) Token: 0x06009596 RID: 38294 RVA: 0x004025B7 File Offset: 0x004007B7
		internal string Url
		{
			get
			{
				return this._url;
			}
		}

		// Token: 0x06009597 RID: 38295 RVA: 0x004025BF File Offset: 0x004007BF
		internal RegisteredHeadScript(Control control, Type type, string key, string script)
		{
			this._control = control;
			this._type = type;
			this._key = key;
			this._script = script;
			this._addScriptTags = true;
			this._url = null;
		}

		// Token: 0x04005343 RID: 21315
		private Control _control;

		// Token: 0x04005344 RID: 21316
		private Type _type;

		// Token: 0x04005345 RID: 21317
		private string _key;

		// Token: 0x04005346 RID: 21318
		private string _script;

		// Token: 0x04005347 RID: 21319
		private bool _addScriptTags;

		// Token: 0x04005348 RID: 21320
		private string _url;
	}
}
