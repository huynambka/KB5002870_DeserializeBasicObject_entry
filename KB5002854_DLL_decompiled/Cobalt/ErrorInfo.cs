using System;

namespace Cobalt;

[Flags]
public enum ErrorInfo
{
	Nil = 0,
	ExpectedFailure = 1,
	UnexpectedFailure = 2,
	Corruption = 6,
	BadClient = 0xA,
	CorruptionOrBadClient = 0xE,
	CoherencyServerResponse = 0x11,
	Transient = 0x21,
	NonProtocol = 0x40
}
