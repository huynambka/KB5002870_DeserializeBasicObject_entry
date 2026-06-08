namespace Microsoft.AnalysisServices.AdomdClient;

internal class SchannelProtocols
{
	public static readonly uint SP_PROT_PCT1_SERVER = 1u;

	public static readonly uint SP_PROT_PCT1_CLIENT = 2u;

	public static readonly uint SP_PROT_PCT1 = SP_PROT_PCT1_SERVER | SP_PROT_PCT1_CLIENT;

	public static readonly uint SP_PROT_SSL2_SERVER = 4u;

	public static readonly uint SP_PROT_SSL2_CLIENT = 8u;

	public static readonly uint SP_PROT_SSL2 = SP_PROT_SSL2_SERVER | SP_PROT_SSL2_CLIENT;

	public static readonly uint SP_PROT_SSL3_SERVER = 16u;

	public static readonly uint SP_PROT_SSL3_CLIENT = 32u;

	public static readonly uint SP_PROT_SSL3 = SP_PROT_SSL3_SERVER | SP_PROT_SSL3_CLIENT;

	public static readonly uint SP_PROT_TLS1_SERVER = 64u;

	public static readonly uint SP_PROT_TLS1_CLIENT = 128u;

	public static readonly uint SP_PROT_TLS1 = SP_PROT_TLS1_SERVER | SP_PROT_TLS1_CLIENT;

	public static readonly uint SP_PROT_SSL3TLS1_CLIENTS = SP_PROT_TLS1_CLIENT | SP_PROT_SSL3_CLIENT;

	public static readonly uint SP_PROT_SSL3TLS1_SERVERS = SP_PROT_TLS1_SERVER | SP_PROT_SSL3_SERVER;

	public static readonly uint SP_PROT_SSL3TLS1 = SP_PROT_SSL3 | SP_PROT_TLS1;

	public static readonly uint SP_PROT_UNI_SERVER = 1073741824u;

	public static readonly uint SP_PROT_UNI_CLIENT = 2147483648u;

	public static readonly uint SP_PROT_UNI = SP_PROT_UNI_SERVER | SP_PROT_UNI_CLIENT;

	public static readonly uint SP_PROT_ALL = uint.MaxValue;

	public static readonly uint SP_PROT_NONE = 0u;

	public static readonly uint SP_PROT_CLIENTS = SP_PROT_PCT1_CLIENT | SP_PROT_SSL2_CLIENT | SP_PROT_SSL3_CLIENT | SP_PROT_UNI_CLIENT | SP_PROT_TLS1_CLIENT;

	public static readonly uint SP_PROT_SERVERS = SP_PROT_PCT1_SERVER | SP_PROT_SSL2_SERVER | SP_PROT_SSL3_SERVER | SP_PROT_UNI_SERVER | SP_PROT_TLS1_SERVER;

	public static readonly uint SP_PROT_TLS1_0_SERVER = SP_PROT_TLS1_SERVER;

	public static readonly uint SP_PROT_TLS1_0_CLIENT = SP_PROT_TLS1_CLIENT;

	public static readonly uint SP_PROT_TLS1_0 = SP_PROT_TLS1_0_SERVER | SP_PROT_TLS1_0_CLIENT;

	public static readonly uint SP_PROT_TLS1_1_SERVER = 256u;

	public static readonly uint SP_PROT_TLS1_1_CLIENT = 512u;

	public static readonly uint SP_PROT_TLS1_1 = SP_PROT_TLS1_1_SERVER | SP_PROT_TLS1_1_CLIENT;

	public static readonly uint SP_PROT_TLS1_2_SERVER = 1024u;

	public static readonly uint SP_PROT_TLS1_2_CLIENT = 2048u;

	public static readonly uint SP_PROT_TLS1_2 = SP_PROT_TLS1_2_SERVER | SP_PROT_TLS1_2_CLIENT;

	public static readonly uint SP_PROT_TLS1_1PLUS_SERVER = SP_PROT_TLS1_1_SERVER | SP_PROT_TLS1_2_SERVER;

	public static readonly uint SP_PROT_TLS1_1PLUS_CLIENT = SP_PROT_TLS1_1_CLIENT | SP_PROT_TLS1_2_CLIENT;

	public static readonly uint SP_PROT_TLS1_1PLUS = SP_PROT_TLS1_1PLUS_SERVER | SP_PROT_TLS1_1PLUS_CLIENT;

	public static readonly uint SP_PROT_TLS1_X_SERVER = SP_PROT_TLS1_0_SERVER | SP_PROT_TLS1_1_SERVER | SP_PROT_TLS1_2_SERVER;

	public static readonly uint SP_PROT_TLS1_X_CLIENT = SP_PROT_TLS1_0_CLIENT | SP_PROT_TLS1_1_CLIENT | SP_PROT_TLS1_2_CLIENT;

	public static readonly uint SP_PROT_TLS1_X = SP_PROT_TLS1_X_SERVER | SP_PROT_TLS1_X_CLIENT;

	public static readonly uint SP_PROT_SSL3TLS1_X_CLIENTS = SP_PROT_TLS1_X_CLIENT | SP_PROT_SSL3_CLIENT;

	public static readonly uint SP_PROT_SSL3TLS1_X_SERVERS = SP_PROT_TLS1_X_SERVER | SP_PROT_SSL3_SERVER;

	public static readonly uint SP_PROT_SSL3TLS1_X = SP_PROT_SSL3 | SP_PROT_TLS1_X;

	public static readonly uint SP_PROT_X_CLIENTS = SP_PROT_CLIENTS | SP_PROT_TLS1_X_CLIENT;

	public static readonly uint SP_PROT_X_SERVERS = SP_PROT_SERVERS | SP_PROT_TLS1_X_SERVER;
}
