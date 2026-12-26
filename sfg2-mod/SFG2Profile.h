#pragma once

// IProfile.h and Memory/IMemory.h are already included by main_android.cpp
// before this file, same as PUBG.h -- no includes needed here.

// GWorld hunt: instead of the much harder GUObjectArray shape (which two
// corrected attempts still didn't find), look for the single global UWorld*
// pointer. Verification uses a real, confirmed-from-this-binary's-own
// reflection metadata offset: UWorld::PersistentLevel sits at +0x20 (found
// by tracing the "PersistentLevel" UPROPERTY name string's relocation
// entries back to their FProperty registration record).
//
// For every 8-byte slot in .bss/.data, treat its value as a UWorld*
// candidate and check:
//   1. candidate is itself a readable pointer
//   2. *(candidate + 0x20) is a readable pointer (this would be
//      World->PersistentLevel, a ULevel*)
//   3. *(PersistentLevel) -- the ULevel's own vtable pointer -- falls
//      inside this module's own mapped range (every UObject-derived C++
//      instance has a vtable as its first 8 bytes, and the vtable itself
//      lives in the binary's own .data.rel.ro/.rodata, i.e. within the
//      module's address range)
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
		const ModuleInfo Mod = MD7::Globals::GMemory->GetUnrealModule();
		const uintptr_t  Base = Mod.GetBase();
		if (!Base)
			return 0;

		const uintptr_t ModStart = Mod.GetStart();
		const uintptr_t ModEnd   = Mod.GetEnd();

		struct Range { uintptr_t start; uintptr_t size; const char* name; };
		static const Range Ranges[] = {
		    {0x46a0000, 0x197c0, "data"},
		    {0x46b97c0, 0x2e59a0, "bss"},
		};

		int found = 0;
		int checked = 0;
		for (const auto& R : Ranges)
		{
			for (uintptr_t off = 0; off + 8 <= R.size; off += 8)
			{
				const uintptr_t SlotAddr = Base + R.start + off;
				checked++;

				const uintptr_t Candidate = MD7::Globals::GMemory->Read<uintptr_t>(SlotAddr);
				if (Candidate == 0)
					continue;
				if (!MD7::Globals::GMemory->IsAddressReadable(Candidate))
					continue;

				const uintptr_t PersistentLevel = MD7::Globals::GMemory->Read<uintptr_t>(Candidate + 0x20);
				if (PersistentLevel == 0)
					continue;
				if (!MD7::Globals::GMemory->IsAddressReadable(PersistentLevel))
					continue;

				const uintptr_t LevelVTable = MD7::Globals::GMemory->Read<uintptr_t>(PersistentLevel);
				const bool bVTableInModule = LevelVTable >= ModStart && LevelVTable < ModEnd;

				if (bVTableInModule)
				{
					found++;
					MD7::Globals::GLogger.FmtWrite(ELogLevel::Info,
					    "SFG2GWORLD region={} rva={:#x} slot={:#x} candidate={:#x} persistentLevel={:#x} levelVTable={:#x}\n",
					    R.name, (R.start + off), SlotAddr, Candidate, PersistentLevel, LevelVTable);
				}
			}
		}

		MD7::Globals::GLogger.FmtWrite(ELogLevel::Info,
		    "SFG2GWORLD complete: {} slots checked, {} plausible\n", checked, found);

		return 0;
	}
};
