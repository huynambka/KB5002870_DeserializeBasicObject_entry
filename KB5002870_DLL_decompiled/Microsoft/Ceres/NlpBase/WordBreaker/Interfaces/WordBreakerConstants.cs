using System;

namespace Microsoft.Ceres.NlpBase.WordBreaker.Interfaces;

[CLSCompliant(false)]
public static class WordBreakerConstants
{
	public const uint NoMoreTextError = 2147751681u;

	public const uint AbortedErrror = 2147751682u;

	public const uint AbortError = 2147751693u;

	public const uint GeneralError = 2147500037u;

	public const uint EndOfTextError = 2147751808u;

	public const uint LanguageLargeWord = 268161u;

	public const uint QueryOnlyError = 2147751810u;

	public const uint BufferTooSmallError = 2147751811u;

	public const uint LanguageDatabaseNotFoundError = 2147751812u;

	public const uint InitFailedError = 2147751813u;

	public const uint SinkQueryOnlyError = 2147751824u;

	public const uint SinkIndexOnlyError = 2147751825u;

	public const uint SinkLargeAttachmentError = 2147751826u;

	public const uint SinkLargeWord = 268179u;
}
