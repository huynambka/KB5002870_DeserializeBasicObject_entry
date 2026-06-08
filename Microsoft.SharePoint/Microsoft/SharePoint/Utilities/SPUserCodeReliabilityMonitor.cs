using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001F4E RID: 8014
	internal class SPUserCodeReliabilityMonitor : IDisposable
	{
		// Token: 0x06013D23 RID: 81187 RVA: 0x007AF1AC File Offset: 0x007AD3AC
		internal SPUserCodeReliabilityMonitor(string label, uint startTag, uint successTag, uint unknownFailureTag, Guid siteSubscriptionId)
		{
			this.TryCreateMonitor(label, startTag, successTag, unknownFailureTag, siteSubscriptionId);
		}

		// Token: 0x06013D24 RID: 81188 RVA: 0x007AF1C1 File Offset: 0x007AD3C1
		public void Dispose()
		{
			this.TryDispose();
		}

		// Token: 0x06013D25 RID: 81189 RVA: 0x007AF1C9 File Offset: 0x007AD3C9
		internal void ExpectedFailure(uint tag, string message, params object[] args)
		{
			this.TryMonitor(true, tag, message, args);
		}

		// Token: 0x06013D26 RID: 81190 RVA: 0x007AF1D5 File Offset: 0x007AD3D5
		internal void UnexpectedFailure(uint tag, string message, params object[] args)
		{
			this.TryMonitor(false, tag, message, args);
		}

		// Token: 0x06013D27 RID: 81191 RVA: 0x007AF1E1 File Offset: 0x007AD3E1
		internal void Success()
		{
			this.TrySuccess();
		}

		// Token: 0x06013D28 RID: 81192 RVA: 0x007AF1E9 File Offset: 0x007AD3E9
		internal static void ExpectedFailure(SPUserCodeReliabilityMonitor monitor, uint tag, string message, params object[] args)
		{
			if (monitor != null)
			{
				monitor.ExpectedFailure(tag, message, args);
			}
		}

		// Token: 0x06013D29 RID: 81193 RVA: 0x007AF1F7 File Offset: 0x007AD3F7
		internal static void UnexpectedFailure(SPUserCodeReliabilityMonitor monitor, uint tag, string message, params object[] args)
		{
			if (monitor != null)
			{
				monitor.UnexpectedFailure(tag, message, args);
			}
		}

		// Token: 0x06013D2A RID: 81194 RVA: 0x007AF208 File Offset: 0x007AD408
		private void TryCreateMonitor(string label, uint startTag, uint successTag, uint unknownFailureTag, Guid siteSubscriptionId)
		{
			try
			{
				this.m_monitor = new SPReliabilityMonitor(label, startTag, successTag, unknownFailureTag, SPLogType.Diagnostic, null);
				this.m_monitor.SiteSubscriptionId = siteSubscriptionId;
			}
			catch (Exception ex)
			{
				this.m_monitor = null;
				try
				{
					ULS.SendTraceTag(17929488U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Reliability monitoring failed to initialize. Failure will be ignored and operation will continue. Exception is {0}.", new object[] { ex.ToString() });
				}
				catch
				{
				}
			}
		}

		// Token: 0x06013D2B RID: 81195 RVA: 0x007AF288 File Offset: 0x007AD488
		private void TryMonitor(bool isExpectedFailure, uint tag, string message, params object[] args)
		{
			try
			{
				if (this.m_monitor != null)
				{
					string text;
					if (!string.IsNullOrEmpty(message))
					{
						if (args != null && 0 < args.Length)
						{
							text = string.Format(CultureInfo.InvariantCulture, message, args);
						}
						else
						{
							text = message;
						}
					}
					else
					{
						text = string.Empty;
					}
					if (isExpectedFailure)
					{
						this.m_monitor.ExpectedFailure(tag, text, null);
					}
					else
					{
						this.m_monitor.UnexpectedFailure(tag, text, null);
					}
				}
			}
			catch (Exception ex)
			{
				try
				{
					ULS.SendTraceTag(17929489U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Reliability monitoring failed to log. Failure will be ignored and operation will continue. Exception is {0}.", new object[] { ex.ToString() });
				}
				catch
				{
				}
			}
		}

		// Token: 0x06013D2C RID: 81196 RVA: 0x007AF33C File Offset: 0x007AD53C
		private void TrySuccess()
		{
			try
			{
				if (this.m_monitor != null)
				{
					this.m_monitor.Success(null);
				}
			}
			catch (Exception ex)
			{
				try
				{
					ULS.SendTraceTag(17929490U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Reliability monitoring failed to log success. Failure will be ignored and operation will continue. Exception is {0}.", new object[] { ex.ToString() });
				}
				catch
				{
				}
			}
		}

		// Token: 0x06013D2D RID: 81197 RVA: 0x007AF3AC File Offset: 0x007AD5AC
		private void TryDispose()
		{
			try
			{
				if (!this.m_disposed)
				{
					this.m_disposed = true;
					if (this.m_monitor != null)
					{
						this.m_monitor.Dispose();
						this.m_monitor = null;
					}
				}
			}
			catch (Exception ex)
			{
				try
				{
					ULS.SendTraceTag(17929491U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Reliability monitoring failed to dispose. Failure will be ignored and operation will continue. Exception is {0}.", new object[] { ex.ToString() });
				}
				catch
				{
				}
			}
		}

		// Token: 0x0400CF74 RID: 53108
		private SPReliabilityMonitor m_monitor;

		// Token: 0x0400CF75 RID: 53109
		private bool m_disposed;
	}
}
