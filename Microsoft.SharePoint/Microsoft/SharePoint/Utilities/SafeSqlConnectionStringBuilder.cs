using System;
using System.Collections;
using System.Data.SqlClient;
using System.Threading;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002709 RID: 9993
	internal class SafeSqlConnectionStringBuilder
	{
		// Token: 0x06018133 RID: 98611 RVA: 0x0091A329 File Offset: 0x00918529
		public SafeSqlConnectionStringBuilder()
		{
			this.m_builder = new SqlConnectionStringBuilder();
		}

		// Token: 0x06018134 RID: 98612 RVA: 0x0091A347 File Offset: 0x00918547
		public SafeSqlConnectionStringBuilder(string connectionString)
		{
			this.m_builder = new SqlConnectionStringBuilder(connectionString);
		}

		// Token: 0x06018135 RID: 98613 RVA: 0x0091A368 File Offset: 0x00918568
		public SafeSqlConnectionStringBuilder(SqlConnectionStringBuilder builder, bool copy = true)
		{
			if (copy)
			{
				this.m_builder = new SqlConnectionStringBuilder();
				using (IEnumerator enumerator = builder.Keys.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						string text = (string)obj;
						object obj2 = builder[text];
						if (obj2 != null && (!(obj2 is string) || !string.IsNullOrEmpty(obj2.ToString())))
						{
							this.m_builder[text] = obj2;
						}
					}
					return;
				}
			}
			this.m_builder = builder;
		}

		// Token: 0x06018136 RID: 98614 RVA: 0x0091A410 File Offset: 0x00918610
		private T locked_read<T>(Func<T> f)
		{
			if (Monitor.TryEnter(this.m_lock, 1000))
			{
				try
				{
					return f();
				}
				finally
				{
					Monitor.Exit(this.m_lock);
				}
			}
			throw new TimeoutException();
		}

		// Token: 0x06018137 RID: 98615 RVA: 0x0091A45C File Offset: 0x0091865C
		private void locked_write(Action f)
		{
			if (Monitor.TryEnter(this.m_lock, 1000))
			{
				try
				{
					this.m_tostring = null;
					f();
					return;
				}
				finally
				{
					Monitor.Exit(this.m_lock);
				}
			}
			throw new TimeoutException();
		}

		// Token: 0x17007426 RID: 29734
		// (get) Token: 0x06018138 RID: 98616 RVA: 0x0091A4B9 File Offset: 0x009186B9
		// (set) Token: 0x06018139 RID: 98617 RVA: 0x0091A4F0 File Offset: 0x009186F0
		public string InitialCatalog
		{
			get
			{
				return this.locked_read<string>(() => this.m_builder.InitialCatalog);
			}
			set
			{
				this.locked_write(delegate
				{
					this.m_builder.InitialCatalog = value;
				});
			}
		}

		// Token: 0x17007427 RID: 29735
		// (get) Token: 0x0601813A RID: 98618 RVA: 0x0091A530 File Offset: 0x00918730
		// (set) Token: 0x0601813B RID: 98619 RVA: 0x0091A564 File Offset: 0x00918764
		public string DataSource
		{
			get
			{
				return this.locked_read<string>(() => this.m_builder.DataSource);
			}
			set
			{
				this.locked_write(delegate
				{
					this.m_builder.DataSource = value;
				});
			}
		}

		// Token: 0x17007428 RID: 29736
		// (get) Token: 0x0601813C RID: 98620 RVA: 0x0091A5A4 File Offset: 0x009187A4
		// (set) Token: 0x0601813D RID: 98621 RVA: 0x0091A5D8 File Offset: 0x009187D8
		public string UserID
		{
			get
			{
				return this.locked_read<string>(() => this.m_builder.UserID);
			}
			set
			{
				this.locked_write(delegate
				{
					this.m_builder.UserID = value;
				});
			}
		}

		// Token: 0x17007429 RID: 29737
		// (get) Token: 0x0601813E RID: 98622 RVA: 0x0091A618 File Offset: 0x00918818
		// (set) Token: 0x0601813F RID: 98623 RVA: 0x0091A64C File Offset: 0x0091884C
		public string Password
		{
			get
			{
				return this.locked_read<string>(() => this.m_builder.Password);
			}
			set
			{
				this.locked_write(delegate
				{
					this.m_builder.Password = value;
				});
			}
		}

		// Token: 0x1700742A RID: 29738
		// (get) Token: 0x06018140 RID: 98624 RVA: 0x0091A68C File Offset: 0x0091888C
		// (set) Token: 0x06018141 RID: 98625 RVA: 0x0091A6C0 File Offset: 0x009188C0
		public string ApplicationName
		{
			get
			{
				return this.locked_read<string>(() => this.m_builder.ApplicationName);
			}
			set
			{
				this.locked_write(delegate
				{
					this.m_builder.ApplicationName = value;
				});
			}
		}

		// Token: 0x1700742B RID: 29739
		// (get) Token: 0x06018142 RID: 98626 RVA: 0x0091A700 File Offset: 0x00918900
		// (set) Token: 0x06018143 RID: 98627 RVA: 0x0091A734 File Offset: 0x00918934
		public string FailoverPartner
		{
			get
			{
				return this.locked_read<string>(() => this.m_builder.FailoverPartner);
			}
			set
			{
				this.locked_write(delegate
				{
					this.m_builder.FailoverPartner = value;
				});
			}
		}

		// Token: 0x1700742C RID: 29740
		// (get) Token: 0x06018144 RID: 98628 RVA: 0x0091A774 File Offset: 0x00918974
		// (set) Token: 0x06018145 RID: 98629 RVA: 0x0091A7A8 File Offset: 0x009189A8
		public string NetworkLibrary
		{
			get
			{
				return this.locked_read<string>(() => this.m_builder.NetworkLibrary);
			}
			set
			{
				this.locked_write(delegate
				{
					this.m_builder.NetworkLibrary = value;
				});
			}
		}

		// Token: 0x1700742D RID: 29741
		// (get) Token: 0x06018146 RID: 98630 RVA: 0x0091A7E8 File Offset: 0x009189E8
		// (set) Token: 0x06018147 RID: 98631 RVA: 0x0091A81C File Offset: 0x00918A1C
		public bool Pooling
		{
			get
			{
				return this.locked_read<bool>(() => this.m_builder.Pooling);
			}
			set
			{
				this.locked_write(delegate
				{
					this.m_builder.Pooling = value;
				});
			}
		}

		// Token: 0x1700742E RID: 29742
		// (get) Token: 0x06018148 RID: 98632 RVA: 0x0091A85C File Offset: 0x00918A5C
		// (set) Token: 0x06018149 RID: 98633 RVA: 0x0091A890 File Offset: 0x00918A90
		public bool Enlist
		{
			get
			{
				return this.locked_read<bool>(() => this.m_builder.Enlist);
			}
			set
			{
				this.locked_write(delegate
				{
					this.m_builder.Enlist = value;
				});
			}
		}

		// Token: 0x1700742F RID: 29743
		// (get) Token: 0x0601814A RID: 98634 RVA: 0x0091A8D0 File Offset: 0x00918AD0
		// (set) Token: 0x0601814B RID: 98635 RVA: 0x0091A904 File Offset: 0x00918B04
		public bool IntegratedSecurity
		{
			get
			{
				return this.locked_read<bool>(() => this.m_builder.IntegratedSecurity);
			}
			set
			{
				this.locked_write(delegate
				{
					this.m_builder.IntegratedSecurity = value;
				});
			}
		}

		// Token: 0x17007430 RID: 29744
		// (get) Token: 0x0601814C RID: 98636 RVA: 0x0091A944 File Offset: 0x00918B44
		// (set) Token: 0x0601814D RID: 98637 RVA: 0x0091A978 File Offset: 0x00918B78
		public bool AsynchronousProcessing
		{
			get
			{
				return this.locked_read<bool>(() => this.m_builder.AsynchronousProcessing);
			}
			set
			{
				this.locked_write(delegate
				{
					this.m_builder.AsynchronousProcessing = value;
				});
			}
		}

		// Token: 0x17007431 RID: 29745
		// (get) Token: 0x0601814E RID: 98638 RVA: 0x0091A9B8 File Offset: 0x00918BB8
		// (set) Token: 0x0601814F RID: 98639 RVA: 0x0091A9EC File Offset: 0x00918BEC
		public bool MultiSubnetFailover
		{
			get
			{
				return this.locked_read<bool>(() => this.m_builder.MultiSubnetFailover);
			}
			set
			{
				this.locked_write(delegate
				{
					this.m_builder.MultiSubnetFailover = value;
				});
			}
		}

		// Token: 0x17007432 RID: 29746
		// (get) Token: 0x06018150 RID: 98640 RVA: 0x0091AA2C File Offset: 0x00918C2C
		// (set) Token: 0x06018151 RID: 98641 RVA: 0x0091AA60 File Offset: 0x00918C60
		public bool Replication
		{
			get
			{
				return this.locked_read<bool>(() => this.m_builder.Replication);
			}
			set
			{
				this.locked_write(delegate
				{
					this.m_builder.Replication = value;
				});
			}
		}

		// Token: 0x17007433 RID: 29747
		// (get) Token: 0x06018152 RID: 98642 RVA: 0x0091AAA0 File Offset: 0x00918CA0
		// (set) Token: 0x06018153 RID: 98643 RVA: 0x0091AAD4 File Offset: 0x00918CD4
		public int ConnectTimeout
		{
			get
			{
				return this.locked_read<int>(() => this.m_builder.ConnectTimeout);
			}
			set
			{
				this.locked_write(delegate
				{
					this.m_builder.ConnectTimeout = value;
				});
			}
		}

		// Token: 0x17007434 RID: 29748
		// (get) Token: 0x06018154 RID: 98644 RVA: 0x0091AB14 File Offset: 0x00918D14
		// (set) Token: 0x06018155 RID: 98645 RVA: 0x0091AB48 File Offset: 0x00918D48
		public int MinPoolSize
		{
			get
			{
				return this.locked_read<int>(() => this.m_builder.MinPoolSize);
			}
			set
			{
				this.locked_write(delegate
				{
					this.m_builder.MinPoolSize = value;
				});
			}
		}

		// Token: 0x17007435 RID: 29749
		// (get) Token: 0x06018156 RID: 98646 RVA: 0x0091AB88 File Offset: 0x00918D88
		// (set) Token: 0x06018157 RID: 98647 RVA: 0x0091ABBC File Offset: 0x00918DBC
		public int MaxPoolSize
		{
			get
			{
				return this.locked_read<int>(() => this.m_builder.MaxPoolSize);
			}
			set
			{
				this.locked_write(delegate
				{
					this.m_builder.MaxPoolSize = value;
				});
			}
		}

		// Token: 0x17007436 RID: 29750
		// (get) Token: 0x06018158 RID: 98648 RVA: 0x0091ABFF File Offset: 0x00918DFF
		// (set) Token: 0x06018159 RID: 98649 RVA: 0x0091AC3C File Offset: 0x00918E3C
		public bool ReadOnlyIntent
		{
			get
			{
				return this.locked_read<bool>(() => this.m_builder.ApplicationIntent == ApplicationIntent.ReadOnly);
			}
			set
			{
				this.locked_write(delegate
				{
					this.m_builder.ApplicationIntent = (value ? ApplicationIntent.ReadOnly : ApplicationIntent.ReadWrite);
				});
			}
		}

		// Token: 0x0601815A RID: 98650 RVA: 0x0091AC6F File Offset: 0x00918E6F
		private string GetOrCreateCachedString()
		{
			if (this.m_tostring == null)
			{
				this.m_tostring = this.m_builder.ToString();
			}
			return this.m_tostring;
		}

		// Token: 0x0601815B RID: 98651 RVA: 0x0091AC90 File Offset: 0x00918E90
		public override string ToString()
		{
			return this.locked_read<string>(new Func<string>(this.GetOrCreateCachedString));
		}

		// Token: 0x0400F543 RID: 62787
		private const int LOCK_TIMEOUT = 1000;

		// Token: 0x0400F544 RID: 62788
		private object m_lock = new object();

		// Token: 0x0400F545 RID: 62789
		private SqlConnectionStringBuilder m_builder;

		// Token: 0x0400F546 RID: 62790
		private string m_tostring;
	}
}
