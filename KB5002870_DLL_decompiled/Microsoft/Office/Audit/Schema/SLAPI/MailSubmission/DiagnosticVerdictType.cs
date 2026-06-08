namespace Microsoft.Office.Audit.Schema.SLAPI.MailSubmission;

public enum DiagnosticVerdictType
{
	None = -1,
	MatchSfvSki = 0,
	MatchSfvSks = 1,
	MatchSfvSkn = 2,
	MatchSfvSfe = 3,
	MatchSfvBlk = 4,
	MatchSfvNspm = 5,
	MatchBulkAsf = 6,
	MatchSpfAsf = 7,
	MatchFormAsf = 8,
	MatchFrameAsf = 9,
	MatchBizInfoAsf = 10,
	MatchObjectAsf = 11,
	MatchJavaAsf = 12,
	MatchEmbedAsf = 13,
	MatchConditionalAsf = 14,
	MatchWebBugsAsf = 15,
	MatchNumericIpAsf = 16,
	MatchUrlRedirectAsf = 17,
	MatchSensitiveWordAsf = 18,
	MatchEmptyMessageAsf = 19,
	MatchBackscatterAsf = 20,
	MatchImgLinksAsf = 21,
	MatchSfvSpm = 22,
	MatchSfvSka = 24,
	MatchSfvSkb = 25,
	MatchSFV = 99
}
