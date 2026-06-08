using System;

namespace Microsoft.Office.Web.Common.Util;

public class PiiSearcherFactory : IPiiSearcherFactory
{
	private readonly ILogSanitizationSettings _settings;

	public static IPiiSearcherFactory Instance { get; } = new PiiSearcherFactory(LogSanitizationSettings.Instance);

	public PiiSearcherFactory(ILogSanitizationSettings settings)
	{
		_settings = settings;
	}

	public IPiiSearcher GetPiiSeacher(PiiSearcherType type)
	{
		switch (type)
		{
		case PiiSearcherType.Url:
			if (!_settings.IsOptimizedUrlSearcherEnabled)
			{
				return new UrlSearcher(_settings);
			}
			return new UrlOptimizedSearcher(_settings);
		case PiiSearcherType.Filename:
			return new FilenameSearcher(_settings);
		case PiiSearcherType.Smtp:
			return new SmtpSearcher(_settings);
		case PiiSearcherType.AccessToken:
			return new AccessTokenSearcher();
		case PiiSearcherType.ProofToken:
			return new ProofTokenSearcher();
		case PiiSearcherType.WopiSrc:
			return new WopiSrcSearcher();
		default:
			throw new ArgumentException($"No IPiiSearcher implementation defined for RequestType.{type}");
		}
	}
}
