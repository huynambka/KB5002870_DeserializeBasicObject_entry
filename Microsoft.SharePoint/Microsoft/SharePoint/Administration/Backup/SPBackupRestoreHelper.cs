using System;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000CA4 RID: 3236
	internal abstract class SPBackupRestoreHelper
	{
		// Token: 0x06008AD8 RID: 35544 RVA: 0x003D52B1 File Offset: 0x003D34B1
		protected SPBackupRestoreHelper(SPBackupRestoreInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			this.m_Information = info;
		}

		// Token: 0x06008AD9 RID: 35545 RVA: 0x003D52CE File Offset: 0x003D34CE
		protected SPBackupRestoreHelper(SPBackupRestoreInformation info, string server, string location, string name)
			: this(info)
		{
			this.Server = server;
			this.Location = location;
			this.Name = name;
		}

		// Token: 0x1700297F RID: 10623
		// (get) Token: 0x06008ADA RID: 35546 RVA: 0x003D52ED File Offset: 0x003D34ED
		public SPBackupRestoreInformation Information
		{
			get
			{
				return this.m_Information;
			}
		}

		// Token: 0x17002980 RID: 10624
		// (get) Token: 0x06008ADB RID: 35547 RVA: 0x003D52F5 File Offset: 0x003D34F5
		// (set) Token: 0x06008ADC RID: 35548 RVA: 0x003D5307 File Offset: 0x003D3507
		public string Name
		{
			get
			{
				return this.Information.GetParameter("SPName");
			}
			internal set
			{
				this.Information.SetParameter("SPName", this.Trim(value));
			}
		}

		// Token: 0x17002981 RID: 10625
		// (get) Token: 0x06008ADD RID: 35549 RVA: 0x003D5320 File Offset: 0x003D3520
		// (set) Token: 0x06008ADE RID: 35550 RVA: 0x003D5332 File Offset: 0x003D3532
		public string Location
		{
			get
			{
				return this.Information.GetParameter("SPLocation");
			}
			set
			{
				this.Information.SetParameter("SPLocation", this.Trim(value));
			}
		}

		// Token: 0x17002982 RID: 10626
		// (get) Token: 0x06008ADF RID: 35551 RVA: 0x003D534B File Offset: 0x003D354B
		// (set) Token: 0x06008AE0 RID: 35552 RVA: 0x003D535D File Offset: 0x003D355D
		public string Server
		{
			get
			{
				return this.Information.GetParameter("SPServer");
			}
			internal set
			{
				this.Information.SetParameter("SPServer", this.Trim(value));
			}
		}

		// Token: 0x17002983 RID: 10627
		// (get) Token: 0x06008AE1 RID: 35553 RVA: 0x003D5376 File Offset: 0x003D3576
		public string NewName
		{
			get
			{
				return this.GetNewValue("SPName");
			}
		}

		// Token: 0x17002984 RID: 10628
		// (get) Token: 0x06008AE2 RID: 35554 RVA: 0x003D5383 File Offset: 0x003D3583
		public string NewLocation
		{
			get
			{
				return this.GetNewValue("SPLocation");
			}
		}

		// Token: 0x17002985 RID: 10629
		// (get) Token: 0x06008AE3 RID: 35555 RVA: 0x003D5390 File Offset: 0x003D3590
		public string NewServer
		{
			get
			{
				return this.GetNewValue("SPServer");
			}
		}

		// Token: 0x17002986 RID: 10630
		// (get) Token: 0x06008AE4 RID: 35556 RVA: 0x003D539D File Offset: 0x003D359D
		public bool HasNewName
		{
			get
			{
				return !string.IsNullOrEmpty(this.NewName);
			}
		}

		// Token: 0x17002987 RID: 10631
		// (get) Token: 0x06008AE5 RID: 35557 RVA: 0x003D53AD File Offset: 0x003D35AD
		public bool HasNewLocation
		{
			get
			{
				return !string.IsNullOrEmpty(this.NewLocation);
			}
		}

		// Token: 0x17002988 RID: 10632
		// (get) Token: 0x06008AE6 RID: 35558 RVA: 0x003D53BD File Offset: 0x003D35BD
		public bool HasNewServer
		{
			get
			{
				return !string.IsNullOrEmpty(this.NewServer);
			}
		}

		// Token: 0x06008AE7 RID: 35559 RVA: 0x003D53CD File Offset: 0x003D35CD
		protected string Trim(string value)
		{
			if (!string.IsNullOrEmpty(value))
			{
				return value.Trim();
			}
			return value;
		}

		// Token: 0x06008AE8 RID: 35560 RVA: 0x003D53E0 File Offset: 0x003D35E0
		protected string GetNewValue(string key)
		{
			SPBackupRestoreParameter parameterObject = this.Information.GetParameterObject(key);
			if (parameterObject != null)
			{
				return parameterObject.InputValue;
			}
			return string.Empty;
		}

		// Token: 0x04004E01 RID: 19969
		private SPBackupRestoreInformation m_Information;
	}
}
