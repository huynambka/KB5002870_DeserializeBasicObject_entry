using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02002718 RID: 10008
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPScaleOutDataRange
	{
		// Token: 0x06018227 RID: 98855 RVA: 0x0091E384 File Offset: 0x0091C584
		internal SPScaleOutDataRange(byte[] rangeStart, byte[] rangeEnd, byte[] lowerSubRangePoint, SPScaleOutDatabaseSubRangeMode lowerSubRangeMode, byte[] upperSubRangePoint, SPScaleOutDatabaseSubRangeMode upperSubRangeMode)
		{
			this.RangeStart = rangeStart;
			this.RangeEnd = rangeEnd;
			this.LowerSubRangePoint = lowerSubRangePoint;
			this.LowerSubRangeMode = lowerSubRangeMode;
			this.UpperSubRangePoint = upperSubRangePoint;
			this.UpperSubRangeMode = upperSubRangeMode;
		}

		// Token: 0x1700744F RID: 29775
		// (get) Token: 0x06018228 RID: 98856 RVA: 0x0091E3B9 File Offset: 0x0091C5B9
		// (set) Token: 0x06018229 RID: 98857 RVA: 0x0091E3C1 File Offset: 0x0091C5C1
		public byte[] RangeStart { get; private set; }

		// Token: 0x17007450 RID: 29776
		// (get) Token: 0x0601822A RID: 98858 RVA: 0x0091E3CA File Offset: 0x0091C5CA
		// (set) Token: 0x0601822B RID: 98859 RVA: 0x0091E3D2 File Offset: 0x0091C5D2
		public byte[] RangeEnd { get; private set; }

		// Token: 0x17007451 RID: 29777
		// (get) Token: 0x0601822C RID: 98860 RVA: 0x0091E3DB File Offset: 0x0091C5DB
		// (set) Token: 0x0601822D RID: 98861 RVA: 0x0091E3E3 File Offset: 0x0091C5E3
		public byte[] LowerSubRangePoint { get; private set; }

		// Token: 0x17007452 RID: 29778
		// (get) Token: 0x0601822E RID: 98862 RVA: 0x0091E3EC File Offset: 0x0091C5EC
		// (set) Token: 0x0601822F RID: 98863 RVA: 0x0091E3F4 File Offset: 0x0091C5F4
		public SPScaleOutDatabaseSubRangeMode LowerSubRangeMode { get; private set; }

		// Token: 0x17007453 RID: 29779
		// (get) Token: 0x06018230 RID: 98864 RVA: 0x0091E3FD File Offset: 0x0091C5FD
		// (set) Token: 0x06018231 RID: 98865 RVA: 0x0091E405 File Offset: 0x0091C605
		public byte[] UpperSubRangePoint { get; private set; }

		// Token: 0x17007454 RID: 29780
		// (get) Token: 0x06018232 RID: 98866 RVA: 0x0091E40E File Offset: 0x0091C60E
		// (set) Token: 0x06018233 RID: 98867 RVA: 0x0091E416 File Offset: 0x0091C616
		public SPScaleOutDatabaseSubRangeMode UpperSubRangeMode { get; private set; }

		// Token: 0x06018234 RID: 98868 RVA: 0x0091E420 File Offset: 0x0091C620
		internal void TrimStaleSubRanges()
		{
			if (this.LowerSubRangeMode == SPScaleOutDatabaseSubRangeMode.Deleted || this.LowerSubRangeMode == SPScaleOutDatabaseSubRangeMode.Changing)
			{
				this.RangeStart = this.LowerSubRangePoint;
				this.LowerSubRangeMode = SPScaleOutDatabaseSubRangeMode.ReadWrite;
				this.LowerSubRangePoint = null;
			}
			if (this.UpperSubRangeMode == SPScaleOutDatabaseSubRangeMode.Deleted || this.UpperSubRangeMode == SPScaleOutDatabaseSubRangeMode.Changing)
			{
				this.RangeEnd = this.UpperSubRangePoint;
				this.UpperSubRangeMode = SPScaleOutDatabaseSubRangeMode.ReadWrite;
				this.UpperSubRangePoint = null;
			}
		}

		// Token: 0x06018235 RID: 98869 RVA: 0x0091E488 File Offset: 0x0091C688
		internal SPScaleOutDataRange TrimInnerSubRange(byte[] innerSubRangeStart, byte[] innerSubRangeEnd)
		{
			if ((SPScaleOutDatabaseMap.CompareCompositeKey(innerSubRangeStart, this.RangeStart) < 0 && SPScaleOutDatabaseMap.CompareCompositeKey(innerSubRangeStart, this.RangeEnd) >= 0) || (SPScaleOutDatabaseMap.CompareCompositeKey(innerSubRangeEnd, this.RangeStart) < 0 && SPScaleOutDatabaseMap.CompareCompositeKey(innerSubRangeEnd, this.RangeEnd) >= 0))
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "ScaleOutDatabaseMappingsInconsistency", new object[0]));
			}
			SPScaleOutDataRange spscaleOutDataRange = this.Clone();
			this.TrimSubRange(innerSubRangeStart, true);
			spscaleOutDataRange.TrimSubRange(innerSubRangeEnd, false);
			return spscaleOutDataRange;
		}

		// Token: 0x06018236 RID: 98870 RVA: 0x0091E504 File Offset: 0x0091C704
		internal void TrimSubRange(byte[] subRangePoint, bool upper)
		{
			if (this.LowerSubRangeMode == SPScaleOutDatabaseSubRangeMode.Deleted || this.LowerSubRangeMode == SPScaleOutDatabaseSubRangeMode.Changing || this.UpperSubRangeMode == SPScaleOutDatabaseSubRangeMode.Deleted || this.LowerSubRangeMode == SPScaleOutDatabaseSubRangeMode.Changing)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "ScaleOutDatabaseMappingsInconsistency", new object[0]));
			}
			if (SPScaleOutDatabaseMap.CompareCompositeKey(subRangePoint, this.RangeStart) < 0)
			{
				if (upper)
				{
					this.RangeEnd = this.RangeStart;
					this.LowerSubRangeMode = SPScaleOutDatabaseSubRangeMode.ReadWrite;
					this.LowerSubRangePoint = null;
					this.UpperSubRangeMode = SPScaleOutDatabaseSubRangeMode.ReadWrite;
					this.UpperSubRangePoint = null;
					return;
				}
			}
			else if (SPScaleOutDatabaseMap.CompareCompositeKey(subRangePoint, this.RangeEnd) >= 0)
			{
				if (!upper)
				{
					this.RangeStart = this.RangeEnd;
					this.LowerSubRangeMode = SPScaleOutDatabaseSubRangeMode.ReadWrite;
					this.LowerSubRangePoint = null;
					this.UpperSubRangeMode = SPScaleOutDatabaseSubRangeMode.ReadWrite;
					this.UpperSubRangePoint = null;
					return;
				}
			}
			else
			{
				if (upper)
				{
					if (SPScaleOutDatabaseMap.CompareCompositeKey(subRangePoint, this.UpperSubRangePoint) <= 0)
					{
						this.UpperSubRangePoint = null;
						this.UpperSubRangeMode = SPScaleOutDatabaseSubRangeMode.ReadWrite;
					}
					if (this.LowerSubRangeMode != SPScaleOutDatabaseSubRangeMode.ReadWrite && SPScaleOutDatabaseMap.CompareCompositeKey(subRangePoint, this.LowerSubRangePoint) < 0)
					{
						this.LowerSubRangePoint = null;
						this.UpperSubRangeMode = SPScaleOutDatabaseSubRangeMode.ReadWrite;
					}
					this.RangeEnd = subRangePoint;
					return;
				}
				if (SPScaleOutDatabaseMap.CompareCompositeKey(subRangePoint, this.LowerSubRangePoint) >= 0)
				{
					this.LowerSubRangePoint = null;
					this.LowerSubRangeMode = SPScaleOutDatabaseSubRangeMode.ReadWrite;
				}
				if (this.UpperSubRangeMode != SPScaleOutDatabaseSubRangeMode.ReadWrite && SPScaleOutDatabaseMap.CompareCompositeKey(subRangePoint, this.UpperSubRangePoint) > 0)
				{
					this.UpperSubRangePoint = null;
					this.UpperSubRangeMode = SPScaleOutDatabaseSubRangeMode.ReadWrite;
				}
				this.RangeStart = subRangePoint;
			}
		}

		// Token: 0x06018237 RID: 98871 RVA: 0x0091E664 File Offset: 0x0091C864
		internal string ToLogString()
		{
			return string.Format(CultureInfo.InvariantCulture, "Range Start: {0}, Range End: {1}, Lower Sub-Range Mode: {2}, Lower Sub-Range Point {3}, Upper Sub-Range Mode: {4}, Upper Sub-Range Point: {5}", new object[]
			{
				SPScaleOutDataRange.GetRangePointString(this.RangeStart),
				SPScaleOutDataRange.GetRangePointString(this.RangeEnd),
				this.LowerSubRangeMode.ToString(),
				SPScaleOutDataRange.GetRangePointString(this.LowerSubRangePoint),
				this.UpperSubRangeMode.ToString(),
				SPScaleOutDataRange.GetRangePointString(this.UpperSubRangePoint)
			});
		}

		// Token: 0x06018238 RID: 98872 RVA: 0x0091E6E8 File Offset: 0x0091C8E8
		private SPScaleOutDataRange Clone()
		{
			return new SPScaleOutDataRange(this.RangeStart, this.RangeEnd, this.LowerSubRangePoint, this.LowerSubRangeMode, this.UpperSubRangePoint, this.UpperSubRangeMode);
		}

		// Token: 0x06018239 RID: 98873 RVA: 0x0091E720 File Offset: 0x0091C920
		private static string GetRangePointString(byte[] rangePoint)
		{
			if (rangePoint != null)
			{
				return BitConverter.ToString(rangePoint);
			}
			return "NULL";
		}
	}
}
