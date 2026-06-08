using System;
using System.ComponentModel;
using System.Data.SqlTypes;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001424 RID: 5156
	[ClientCallableType(Name = "FieldGeolocationValue", ValueObject = true, ServerTypeId = "{97650AFF-7E7B-44BE-AC6E-D559F7F897A2}")]
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPFieldGeolocationValue
	{
		// Token: 0x0600CEFD RID: 52989 RVA: 0x00529F8D File Offset: 0x0052818D
		public SPFieldGeolocationValue()
		{
		}

		// Token: 0x0600CEFE RID: 52990 RVA: 0x00529FC5 File Offset: 0x005281C5
		public SPFieldGeolocationValue(string fieldValue)
		{
			this.SetPointFromWellKnownText(fieldValue);
		}

		// Token: 0x0600CEFF RID: 52991 RVA: 0x0052A004 File Offset: 0x00528204
		public SPFieldGeolocationValue(double latitude, double longitude)
		{
			this.m_latitude = new double?(latitude);
			this.m_longitude = new double?(longitude);
		}

		// Token: 0x0600CF00 RID: 52992 RVA: 0x0052A060 File Offset: 0x00528260
		public SPFieldGeolocationValue(double latitude, double longitude, double altitude, double measure)
		{
			this.m_latitude = new double?(latitude);
			this.m_longitude = new double?(longitude);
			this.m_altitude = new double?(altitude);
			this.m_measure = new double?(measure);
		}

		// Token: 0x17003EC5 RID: 16069
		// (get) Token: 0x0600CF01 RID: 52993 RVA: 0x0052A0D4 File Offset: 0x005282D4
		// (set) Token: 0x0600CF02 RID: 52994 RVA: 0x0052A0F8 File Offset: 0x005282F8
		[DefaultValue(-99999.0)]
		[ClientCallable]
		public double Latitude
		{
			get
			{
				if (this.m_latitude == null)
				{
					return -99999.0;
				}
				return this.m_latitude.Value;
			}
			set
			{
				this.m_latitude = new double?(value);
			}
		}

		// Token: 0x17003EC6 RID: 16070
		// (get) Token: 0x0600CF03 RID: 52995 RVA: 0x0052A106 File Offset: 0x00528306
		// (set) Token: 0x0600CF04 RID: 52996 RVA: 0x0052A12A File Offset: 0x0052832A
		[DefaultValue(-99999.0)]
		[ClientCallable]
		public double Longitude
		{
			get
			{
				if (this.m_longitude == null)
				{
					return -99999.0;
				}
				return this.m_longitude.Value;
			}
			set
			{
				this.m_longitude = new double?(value);
			}
		}

		// Token: 0x17003EC7 RID: 16071
		// (get) Token: 0x0600CF05 RID: 52997 RVA: 0x0052A138 File Offset: 0x00528338
		// (set) Token: 0x0600CF06 RID: 52998 RVA: 0x0052A15C File Offset: 0x0052835C
		[ClientCallable]
		public double Altitude
		{
			get
			{
				if (this.m_altitude == null)
				{
					return 0.0;
				}
				return this.m_altitude.Value;
			}
			set
			{
				this.m_altitude = new double?(value);
			}
		}

		// Token: 0x17003EC8 RID: 16072
		// (get) Token: 0x0600CF07 RID: 52999 RVA: 0x0052A16A File Offset: 0x0052836A
		// (set) Token: 0x0600CF08 RID: 53000 RVA: 0x0052A18E File Offset: 0x0052838E
		[ClientCallable]
		public double Measure
		{
			get
			{
				if (this.m_measure == null)
				{
					return 0.0;
				}
				return this.m_measure.Value;
			}
			set
			{
				this.m_measure = new double?(value);
			}
		}

		// Token: 0x0600CF09 RID: 53001 RVA: 0x0052A19C File Offset: 0x0052839C
		private void SetPointFromWellKnownText(string wellKnownTextValue)
		{
			object obj = null;
			if (SPFieldGeolocation.IsSqlClrTypesAssemblyInstalled())
			{
				try
				{
					if (!SPFieldGeolocation.TryCreateSqlGeographyFromWellKnownText(wellKnownTextValue, SPFieldGeolocation.GeographyType, out obj))
					{
						return;
					}
				}
				catch (FormatException)
				{
					throw new SPFieldValidationException(SPResource.GetString(Thread.CurrentThread.CurrentCulture, "InvalidGeolocationWkt", new object[0]));
				}
				Type sqlGeographyType = SPFieldGeolocation.GetSqlGeographyType();
				SqlDouble sqlDouble = (SqlDouble)sqlGeographyType.InvokeMember("Lat", BindingFlags.GetProperty, null, obj, null, CultureInfo.InvariantCulture);
				SqlDouble sqlDouble2 = (SqlDouble)sqlGeographyType.InvokeMember("Long", BindingFlags.GetProperty, null, obj, null, CultureInfo.InvariantCulture);
				SqlDouble sqlDouble3 = (SqlDouble)sqlGeographyType.InvokeMember("Z", BindingFlags.GetProperty, null, obj, null, CultureInfo.InvariantCulture);
				SqlDouble sqlDouble4 = (SqlDouble)sqlGeographyType.InvokeMember("M", BindingFlags.GetProperty, null, obj, null, CultureInfo.InvariantCulture);
				this.m_latitude = new double?(sqlDouble.Value);
				this.m_longitude = new double?(sqlDouble2.Value);
				if (sqlDouble3.IsNull == SqlBoolean.False)
				{
					this.m_altitude = new double?(sqlDouble3.Value);
				}
				else
				{
					this.m_altitude = null;
				}
				if (sqlDouble4.IsNull == SqlBoolean.False)
				{
					this.m_measure = new double?(sqlDouble4.Value);
					return;
				}
				this.m_measure = null;
				return;
			}
			throw new SPFieldValidationException(SPResource.GetString(Thread.CurrentThread.CurrentCulture, "SqlClrTypesAssemblyNotPresent", new object[0]));
		}

		// Token: 0x0600CF0A RID: 53002 RVA: 0x0052A33C File Offset: 0x0052853C
		private string GetPointAsWellKnownText()
		{
			if (this.m_altitude != null || this.m_measure != null)
			{
				return string.Format(CultureInfo.InvariantCulture, "Point ({0} {1} {2} {3})", new object[] { this.Longitude, this.Latitude, this.Altitude, this.Measure });
			}
			return string.Format(CultureInfo.InvariantCulture, "Point ({0} {1})", new object[] { this.Longitude, this.Latitude });
		}

		// Token: 0x0600CF0B RID: 53003 RVA: 0x0052A3E6 File Offset: 0x005285E6
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			return this.GetPointAsWellKnownText();
		}

		// Token: 0x04008447 RID: 33863
		private const double OutOfBoundGeoCoordinate = -99999.0;

		// Token: 0x04008448 RID: 33864
		private const string PointZMWKTValueFormat = "Point ({0} {1} {2} {3})";

		// Token: 0x04008449 RID: 33865
		private const string PointWKTValueFormat = "Point ({0} {1})";

		// Token: 0x0400844A RID: 33866
		private double? m_latitude = null;

		// Token: 0x0400844B RID: 33867
		private double? m_longitude = null;

		// Token: 0x0400844C RID: 33868
		private double? m_measure = null;

		// Token: 0x0400844D RID: 33869
		private double? m_altitude = null;
	}
}
