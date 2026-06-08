using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Flighting.Runtime
{
	// Token: 0x02001AAC RID: 6828
	internal abstract class RotationHash
	{
		// Token: 0x060110EB RID: 69867 RVA: 0x0069B5C6 File Offset: 0x006997C6
		protected RotationHash(IFlight flight)
		{
			if (flight == null)
			{
				throw new ArgumentNullException("flight");
			}
			this.Flight = flight;
			this.HashAlgorithm = this.GetHashAlgorithm();
		}

		// Token: 0x060110EC RID: 69868 RVA: 0x0069B5EF File Offset: 0x006997EF
		public static RotationHash CreateInstance(IFlight flight)
		{
			if (flight is IFlightAB)
			{
				return new RotationHashSpoAB(flight);
			}
			if (flight.IsCrossWorkload)
			{
				return new RotationHashCrossWorkload(flight);
			}
			return new RotationHashSpoInternal(flight);
		}

		// Token: 0x060110ED RID: 69869 RVA: 0x0069B618 File Offset: 0x00699818
		public virtual bool ShouldRotate(string user, string siteSubscriptionId, string companyId)
		{
			ULS.SendTraceTag(20018199U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "Entering ShouldRotate - Flight {0}:{1} - user {2}, siteSubscriptionId {3}, companyId {4}", new object[]
			{
				this.Flight.NumberLine,
				this.Flight.Name,
				user,
				siteSubscriptionId,
				companyId
			});
			if (string.IsNullOrWhiteSpace(this.Flight.Rotate))
			{
				ULS.SendTraceTag(20018200U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "ShouldRotate - Flight {0}:{1} - Exit with false: Rotate is not specified", new object[]
				{
					this.Flight.NumberLine,
					this.Flight.Name
				});
				return false;
			}
			ULS.SendTraceTag(20018201U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "ShouldRotate - Flight {0}:{1} starts with Rotate status {2} and StartTimeUtc {3}", new object[]
			{
				this.Flight.NumberLine,
				this.Flight.Name,
				this.Flight.Rotate,
				this.Flight.StartTimeUtc
			});
			string text = this.Flight.Rotate.Trim();
			if (this.Flight.StartTimeUtc > DateTime.UtcNow || text.Equals("norotate", StringComparison.OrdinalIgnoreCase) || text.Equals("0%", StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(20018202U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "ShouldRotate - Flight {0}:{1} - Exit with false: Norotate", new object[]
				{
					this.Flight.NumberLine,
					this.Flight.Name
				});
				return false;
			}
			if (text.Equals("100%", StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(20018203U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "ShouldRotate - Flight {0}:{1} - Exit with true: 100%", new object[]
				{
					this.Flight.NumberLine,
					this.Flight.Name
				});
				return true;
			}
			string tenant = this.GetTenant(siteSubscriptionId, companyId);
			ULS.SendTraceTag(20018204U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "ShouldRotate - Flight {0}:{1} - Got Tenant {2}", new object[]
			{
				this.Flight.NumberLine,
				this.Flight.Name,
				tenant
			});
			int num = this.ComputeHash(user, tenant);
			if (num < 0)
			{
				return false;
			}
			if (RotationHash.IsPercentageValue(text))
			{
				int num2;
				int num3;
				this.GetBucketRangeFromPercentageString(text, out num2, out num3);
				return RotationHash.IsValueInRange(num, num2, num3);
			}
			string[] array = text.Split(new char[] { ':' });
			foreach (string text2 in array)
			{
				int num2;
				int num3;
				RotationHash.GetBucketRangeFromRangeString(text2, out num2, out num3);
				if (RotationHash.IsValueInRange(num, num2, num3))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060110EE RID: 69870
		protected abstract HashAlgorithm GetHashAlgorithm();

		// Token: 0x060110EF RID: 69871
		protected abstract string GetTenant(string siteSubscriptionId, string companyId);

		// Token: 0x060110F0 RID: 69872
		protected abstract void GetBucketRange(int rangeSize, out int begin, out int end);

		// Token: 0x060110F1 RID: 69873
		protected abstract string GetTenantHashInput(string tenant, string numberLine);

		// Token: 0x060110F2 RID: 69874 RVA: 0x0069B8C4 File Offset: 0x00699AC4
		protected int ComputeHash(string input)
		{
			input = input.ToLowerInvariant();
			byte[] bytes = Encoding.UTF8.GetBytes(input);
			byte[] array = this.HashAlgorithm.ComputeHash(bytes);
			uint num = 0U;
			for (int i = 0; i < 4; i++)
			{
				num <<= 8;
				num |= (uint)array[i];
			}
			return (int)(num % 1000U);
		}

		// Token: 0x060110F3 RID: 69875 RVA: 0x0069B914 File Offset: 0x00699B14
		protected virtual string GetUserHashInput(string user, string numberLine)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[] { numberLine, user });
		}

		// Token: 0x060110F4 RID: 69876 RVA: 0x0069B940 File Offset: 0x00699B40
		private void GetBucketRangeFromPercentageString(string rotate, out int begin, out int end)
		{
			string text = rotate.Remove(rotate.Length - 1);
			int num = (int)(float.Parse(text, CultureInfo.InvariantCulture) * 10f);
			this.GetBucketRange(num, out begin, out end);
		}

		// Token: 0x060110F5 RID: 69877 RVA: 0x0069B978 File Offset: 0x00699B78
		private static void GetBucketRangeFromRangeString(string rangeString, out int begin, out int end)
		{
			string[] array = rangeString.Split(new char[] { ',' });
			if (array.Length != 2)
			{
				string text = string.Format("Expect 2 parts in a rotate range but got {0}: {1}", array.Length, rangeString);
				ULS.SendTraceTag(6137690U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.High, text);
				throw new FormatException(text);
			}
			begin = int.Parse(array[0], CultureInfo.InvariantCulture);
			end = int.Parse(array[1], CultureInfo.InvariantCulture);
			if (begin < 0 || end < 0 || begin > 999 || end > 999)
			{
				string text2 = string.Format("Invalid rotate range, begin ({0}) and end ({1}) must be within range [0,999].", begin, end);
				ULS.SendTraceTag(7156831U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.High, text2);
				throw new FormatException(text2);
			}
			if (begin >= end)
			{
				string text3 = string.Format("Invalid rotate range, begin {0} must be less than end {1}", begin, end);
				ULS.SendTraceTag(6137691U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.High, text3);
				throw new FormatException(text3);
			}
		}

		// Token: 0x060110F6 RID: 69878 RVA: 0x0069BA74 File Offset: 0x00699C74
		private int ComputeHash(string user, string tenant)
		{
			int num = -1;
			string hashInput = this.GetHashInput(user, tenant);
			if (!string.IsNullOrWhiteSpace(hashInput))
			{
				num = this.ComputeHash(hashInput);
			}
			ULS.SendTraceTag(6123850U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "Rotation hash for flight {0}:{1} is {2}", new object[]
			{
				this.Flight.NumberLine,
				this.Flight.Name,
				num
			});
			return num;
		}

		// Token: 0x060110F7 RID: 69879 RVA: 0x0069BAE0 File Offset: 0x00699CE0
		private string GetHashInput(string user, string tenant)
		{
			string numberLine = this.Flight.NumberLine;
			string name = this.Flight.Name;
			List<string> list = this.Flight.RotateOn.ToList<string>();
			string text = null;
			if (RotationHash.IsRotateOnUser(list))
			{
				if (!string.IsNullOrWhiteSpace(user))
				{
					text = this.GetUserHashInput(user, numberLine);
				}
			}
			else
			{
				if (!RotationHash.IsRotateOnTenant(list))
				{
					string text2 = string.Format(CultureInfo.InvariantCulture, "Unsupported value for RotateOn: \"{0}\". Specify \"{1}\" or \"{1},{2}\" to rotate on user, \"{2}\" to rotate on tenant", new object[]
					{
						string.Join(",", list),
						"user",
						"tenant"
					});
					ULS.SendTraceTag(6137692U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.High, text2);
					throw new FormatException(text2);
				}
				if (!string.IsNullOrWhiteSpace(tenant))
				{
					text = this.GetTenantHashInput(tenant, numberLine);
				}
			}
			return text;
		}

		// Token: 0x060110F8 RID: 69880 RVA: 0x0069BBA3 File Offset: 0x00699DA3
		private static bool IsPercentageValue(string rotate)
		{
			return rotate.Last<char>() == '%';
		}

		// Token: 0x060110F9 RID: 69881 RVA: 0x0069BBAF File Offset: 0x00699DAF
		private static bool IsValueInRange(int value, int begin, int end)
		{
			return (begin <= value && value <= end) || (end < begin && (value <= end || value >= begin));
		}

		// Token: 0x060110FA RID: 69882 RVA: 0x0069BBCE File Offset: 0x00699DCE
		private static bool IsRotateOnTenant(List<string> rotateOn)
		{
			return rotateOn != null && rotateOn.Count == 1 && "tenant".Equals(rotateOn.Single<string>(), StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x060110FB RID: 69883 RVA: 0x0069BBF0 File Offset: 0x00699DF0
		private static bool IsRotateOnUser(List<string> rotateOn)
		{
			return rotateOn == null || rotateOn.Count == 0 || (rotateOn.Count == 1 && "user".Equals(rotateOn.Single<string>(), StringComparison.OrdinalIgnoreCase)) || (rotateOn.Count == 2 && "user".Equals(rotateOn.First<string>(), StringComparison.OrdinalIgnoreCase) && "tenant".Equals(rotateOn.Last<string>(), StringComparison.OrdinalIgnoreCase));
		}

		// Token: 0x0400AEF3 RID: 44787
		protected const int HashCount = 1000;

		// Token: 0x0400AEF4 RID: 44788
		protected IFlight Flight;

		// Token: 0x0400AEF5 RID: 44789
		private HashAlgorithm HashAlgorithm;
	}
}
