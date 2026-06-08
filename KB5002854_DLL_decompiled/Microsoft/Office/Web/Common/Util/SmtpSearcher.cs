using System;
using System.Collections.Generic;
using Microsoft.Exchange.Management.DataMining;

namespace Microsoft.Office.Web.Common.Util;

public class SmtpSearcher : IPiiSearcher
{
	private readonly ILogSanitizationSettings _settings;

	private readonly Func<string, List<GenericPiiMatch>> _getMatches;

	public SmtpSearcher(ILogSanitizationSettings settings)
	{
		_settings = settings;
		if (_settings.IsExchangePiiProcessingDllAvailable)
		{
			_getMatches = GetMatchesActual;
		}
		else
		{
			_getMatches = GetMatchesDummy;
		}
	}

	public List<GenericPiiMatch> GetMatches(string input)
	{
		return _getMatches(input);
	}

	internal List<GenericPiiMatch> GetMatchesActual(string input)
	{
		int num = 0;
		SmtpAddressData val = null;
		List<GenericPiiMatch> list = new List<GenericPiiMatch>();
		checked
		{
			while ((val = SmtpAddressData.Find(input, num, (ParseOption)0)) != null)
			{
				list.Add(new GenericPiiMatch(val.Address.Start, val.Address.Start + val.Address.Length));
				num = val.Address.Start + val.Address.Length;
			}
			return list;
		}
	}

	internal List<GenericPiiMatch> GetMatchesDummy(string input)
	{
		return new List<GenericPiiMatch>();
	}
}
