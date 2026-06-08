using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Flighting.Runtime;

internal abstract class RotationHash
{
	protected const int HashCount = 1000;

	protected IFlight Flight;

	private HashAlgorithm HashAlgorithm;

	protected RotationHash(IFlight flight)
	{
		if (flight == null)
		{
			throw new ArgumentNullException("flight");
		}
		Flight = flight;
		HashAlgorithm = GetHashAlgorithm();
	}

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

	public virtual bool ShouldRotate(string user, string siteSubscriptionId, string companyId)
	{
		ULS.SendTraceTag(20018199u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "Entering ShouldRotate - Flight {0}:{1} - user {2}, siteSubscriptionId {3}, companyId {4}", Flight.NumberLine, Flight.Name, user, siteSubscriptionId, companyId);
		if (string.IsNullOrWhiteSpace(Flight.Rotate))
		{
			ULS.SendTraceTag(20018200u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "ShouldRotate - Flight {0}:{1} - Exit with false: Rotate is not specified", Flight.NumberLine, Flight.Name);
			return false;
		}
		ULS.SendTraceTag(20018201u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "ShouldRotate - Flight {0}:{1} starts with Rotate status {2} and StartTimeUtc {3}", Flight.NumberLine, Flight.Name, Flight.Rotate, Flight.StartTimeUtc);
		string text = Flight.Rotate.Trim();
		if (Flight.StartTimeUtc > DateTime.UtcNow || text.Equals("norotate", StringComparison.OrdinalIgnoreCase) || text.Equals("0%", StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(20018202u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "ShouldRotate - Flight {0}:{1} - Exit with false: Norotate", Flight.NumberLine, Flight.Name);
			return false;
		}
		if (text.Equals("100%", StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(20018203u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "ShouldRotate - Flight {0}:{1} - Exit with true: 100%", Flight.NumberLine, Flight.Name);
			return true;
		}
		string tenant = GetTenant(siteSubscriptionId, companyId);
		ULS.SendTraceTag(20018204u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "ShouldRotate - Flight {0}:{1} - Got Tenant {2}", Flight.NumberLine, Flight.Name, tenant);
		int num = ComputeHash(user, tenant);
		if (num < 0)
		{
			return false;
		}
		int begin;
		int end;
		if (IsPercentageValue(text))
		{
			GetBucketRangeFromPercentageString(text, out begin, out end);
			return IsValueInRange(num, begin, end);
		}
		string[] array = text.Split(':');
		string[] array2 = array;
		foreach (string rangeString in array2)
		{
			GetBucketRangeFromRangeString(rangeString, out begin, out end);
			if (IsValueInRange(num, begin, end))
			{
				return true;
			}
		}
		return false;
	}

	protected abstract HashAlgorithm GetHashAlgorithm();

	protected abstract string GetTenant(string siteSubscriptionId, string companyId);

	protected abstract void GetBucketRange(int rangeSize, out int begin, out int end);

	protected abstract string GetTenantHashInput(string tenant, string numberLine);

	protected int ComputeHash(string input)
	{
		input = input.ToLowerInvariant();
		byte[] bytes = Encoding.UTF8.GetBytes(input);
		byte[] array = HashAlgorithm.ComputeHash(bytes);
		uint num = 0u;
		for (int i = 0; i < 4; i++)
		{
			num <<= 8;
			num |= array[i];
		}
		return (int)(num % 1000);
	}

	protected virtual string GetUserHashInput(string user, string numberLine)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[2] { numberLine, user });
	}

	private void GetBucketRangeFromPercentageString(string rotate, out int begin, out int end)
	{
		string s = rotate.Remove(rotate.Length - 1);
		int rangeSize = (int)(float.Parse(s, CultureInfo.InvariantCulture) * 10f);
		GetBucketRange(rangeSize, out begin, out end);
	}

	private static void GetBucketRangeFromRangeString(string rangeString, out int begin, out int end)
	{
		string[] array = rangeString.Split(',');
		if (array.Length != 2)
		{
			string text = $"Expect 2 parts in a rotate range but got {array.Length}: {rangeString}";
			ULS.SendTraceTag(6137690u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.High, text);
			throw new FormatException(text);
		}
		begin = int.Parse(array[0], CultureInfo.InvariantCulture);
		end = int.Parse(array[1], CultureInfo.InvariantCulture);
		if (begin < 0 || end < 0 || begin > 999 || end > 999)
		{
			string text2 = $"Invalid rotate range, begin ({begin}) and end ({end}) must be within range [0,999].";
			ULS.SendTraceTag(7156831u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.High, text2);
			throw new FormatException(text2);
		}
		if (begin >= end)
		{
			string text3 = $"Invalid rotate range, begin {begin} must be less than end {end}";
			ULS.SendTraceTag(6137691u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.High, text3);
			throw new FormatException(text3);
		}
	}

	private int ComputeHash(string user, string tenant)
	{
		int num = -1;
		string hashInput = GetHashInput(user, tenant);
		if (!string.IsNullOrWhiteSpace(hashInput))
		{
			num = ComputeHash(hashInput);
		}
		ULS.SendTraceTag(6123850u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "Rotation hash for flight {0}:{1} is {2}", Flight.NumberLine, Flight.Name, num);
		return num;
	}

	private string GetHashInput(string user, string tenant)
	{
		string numberLine = Flight.NumberLine;
		_ = Flight.Name;
		List<string> list = Flight.RotateOn.ToList();
		string result = null;
		if (IsRotateOnUser(list))
		{
			if (!string.IsNullOrWhiteSpace(user))
			{
				result = GetUserHashInput(user, numberLine);
			}
		}
		else
		{
			if (!IsRotateOnTenant(list))
			{
				string text = string.Format(CultureInfo.InvariantCulture, "Unsupported value for RotateOn: \"{0}\". Specify \"{1}\" or \"{1},{2}\" to rotate on user, \"{2}\" to rotate on tenant", new object[3]
				{
					string.Join(",", list),
					"user",
					"tenant"
				});
				ULS.SendTraceTag(6137692u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.High, text);
				throw new FormatException(text);
			}
			if (!string.IsNullOrWhiteSpace(tenant))
			{
				result = GetTenantHashInput(tenant, numberLine);
			}
		}
		return result;
	}

	private static bool IsPercentageValue(string rotate)
	{
		return rotate.Last() == '%';
	}

	private static bool IsValueInRange(int value, int begin, int end)
	{
		if (begin > value || value > end)
		{
			if (end < begin)
			{
				if (value > end)
				{
					return value >= begin;
				}
				return true;
			}
			return false;
		}
		return true;
	}

	private static bool IsRotateOnTenant(List<string> rotateOn)
	{
		if (rotateOn != null && rotateOn.Count == 1)
		{
			return "tenant".Equals(rotateOn.Single(), StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private static bool IsRotateOnUser(List<string> rotateOn)
	{
		if (rotateOn != null && rotateOn.Count != 0 && (rotateOn.Count != 1 || !"user".Equals(rotateOn.Single(), StringComparison.OrdinalIgnoreCase)))
		{
			if (rotateOn.Count == 2 && "user".Equals(rotateOn.First(), StringComparison.OrdinalIgnoreCase))
			{
				return "tenant".Equals(rotateOn.Last(), StringComparison.OrdinalIgnoreCase);
			}
			return false;
		}
		return true;
	}
}
