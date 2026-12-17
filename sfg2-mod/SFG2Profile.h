#pragma once

#include "../../IProfile.h"

// Custom profile for Special Forces Group 2 (com.ForgeGames.SpecialForcesGroup2),
// UE 4.22.3 (2019). UEAnalyzerKitty's generic anchor-string heuristics don't apply
// to this old engine build (the exec-command strings it looks for don't exist in
// this binary), so GUObjectArray is hardcoded here instead.
//
// Found via: scanning every ADRP+ADD/LDR pair in .text for addresses landing in
// .bss/.data, then taking the single address referenced far more than any other
// (195 references vs. a distant second place of 8) -- GUObjectArray is one of the
// hottest globals in any UE4 binary, so this frequency gap is a strong signal.
// RVA 0x46b9c30 in libUE4.so (file offset == vaddr for this binary's sections).

class SFG2Profile : public IProfile
{
public:
	SFG2Profile() = default;

	std::vector<std::string> GetSupportedGames() const override
	{
		return {
		    "com.ForgeGames.SpecialForcesGroup2",
		};
	}

	uintptr_t GetGObjects() const override
	{
		const uintptr_t Base = MD7::Globals::GMemory->GetUnrealModule().GetBase();
		if (!Base)
			return 0;

		const uintptr_t Candidate = Base + 0x46b9c30;
		MD7::Globals::GLogger.FmtWrite(ELogLevel::Info,
		    "SFG2Profile::GetGObjects: Base={:#x} Candidate={:#x}\n", Base, Candidate);
		return Candidate;
	}
};
