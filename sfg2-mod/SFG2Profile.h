#pragma once

// IProfile.h and Memory/IMemory.h are already included by main_android.cpp
// before this file, same as PUBG.h -- no includes needed here.

// Corrected layout (confirmed against community UE4Dumper source for pre-4.23
// engines, which is what SFG2's 4.22.3 is):
//
//   struct FChunkedFixedUObjectArray {   // <- what GetGObjects() must return
//       FUObjectItem** Objects;          // +0  (ptr)
//       FUObjectItem*  PreAllocatedObjects; // +8  (ptr, often NULL)
//       int32 MaxElements;               // +16
//       int32 NumElements;               // +20
//       int32 MaxChunks;                 // +24
//       int32 NumChunks;                 // +28
//   };
//
// My first pass read ints at +8/+12/+16/+20, which actually overlaps the
// PreAllocatedObjects pointer -- wrong offsets, not necessarily a wrong
// candidate address. Re-checking every earlier candidate with the correct
// layout in one run.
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

		static const uintptr_t Candidates[] = {
		    0x46b97c0, 0x46b9848, 0x46b9860, 0x46b9b40, 0x46b9b90, 0x46b9be0,
		    0x46b9c30, 0x46b9c38, 0x46b9c3c, 0x46b9c40, 0x46b9ca0, 0x46b9cc0,
		    0x46b9d50, 0x46b9db8, 0x46b9de0, 0x46ba280, 0x46ba300, 0x46ba630,
		    0x46ba650, 0x46ba668, 0x46ba680, 0x46ba698, 0x46ba6b0, 0x46ba6c8,
		    0x46ba6e0, 0x46ba6f8, 0x46ba710, 0x46ba728, 0x46ba740, 0x46ba758,
		    0x46ba770, 0x46ba788, 0x46baba0, 0x46bac18, 0x46bacc0, 0x46bacf8,
		    0x46bb0d0, 0x46bb0f0, 0x46bb100, 0x46bb110, 0x46bb128, 0x46bb140,
		    0x46bb158, 0x46bb170, 0x46bb520, 0x46bb560, 0x46bb5a0, 0x46bb628,
		    0x46bb670, 0x46bb6b0, 0x46bb700, 0x46bb750, 0x46bb7a0, 0x46bb7f0,
		    0x46bb840, 0x46bb890, 0x46bb8e8, 0x46bb938, 0x46bb988, 0x46bb9d8,
		    0x46bba28, 0x46bba78, 0x46bbac8, 0x46bbb18, 0x46bbed0, 0x46bbf10,
		    0x46bbf60, 0x46bbfb0, 0x46bc050, 0x46bc0a0, 0x46bc0f0, 0x46bc140,
		    0x46bc180, 0x46bc1c0, 0x46bc240, 0x46bc2d8, 0x46bc3c0, 0x46bc790,
		    0x46bc918, 0x46bc978, 0x46bc9b8, 0x46bca18, 0x46bca68, 0x46bcab8,
		    0x46bcb08, 0x46bcb58, 0x46bcba8, 0x46bcf80, 0x46bcfb0, 0x46bcff0,
		    0x46bd030, 0x46bd080, 0x46bd0d0, 0x46bd118, 0x46bd160, 0x46bd1a0,
		    0x46bd1f8, 0x46bd238, 0x46bd278, 0x46bd2c0, 0x46bd310, 0x46bd360,
		    0x46bd3b0, 0x46bd3f0, 0x46bd458, 0x46bd4a8, 0x46bd518, 0x46bd560,
		    0x46bd5c8, 0x46bd618, 0x46bd668, 0x46bd6c0, 0x46e79c0, 0x481d370,
		    0x48286e0, 0x4835e88, 0x4843520, 0x4843550, 0x4843580, 0x48435b0,
		    0x48439d0, 0x4843a70, 0x4843b68, 0x4843bd0, 0x4843c00, 0x4843c30,
		    0x4843cb0, 0x4843ce0, 0x4843d10, 0x4844b60, 0x4844b98, 0x4846330,
		    0x4847230, 0x48510d8, 0x485ca00, 0x496f730,
		};

		int logged = 0;
		for (uintptr_t Rva : Candidates)
		{
			const uintptr_t Addr = Base + Rva;

			const uintptr_t ObjectsPtr = MD7::Globals::GMemory->Read<uintptr_t>(Addr);
			const int32_t   MaxElements = MD7::Globals::GMemory->Read<int32_t>(Addr + 16);
			const int32_t   NumElements = MD7::Globals::GMemory->Read<int32_t>(Addr + 20);
			const int32_t   MaxChunks   = MD7::Globals::GMemory->Read<int32_t>(Addr + 24);
			const int32_t   NumChunks   = MD7::Globals::GMemory->Read<int32_t>(Addr + 28);

			const bool bObjectsPtrReadable = ObjectsPtr != 0 && MD7::Globals::GMemory->IsAddressReadable(ObjectsPtr);

			const bool bPlausible =
			    bObjectsPtrReadable &&
			    NumElements > 0 && NumElements < 5000000 &&
			    MaxElements >= NumElements && MaxElements < 5000000 &&
			    NumChunks > 0 && NumChunks < 2000 &&
			    MaxChunks >= NumChunks && MaxChunks < 2000;

			if (bPlausible)
			{
				logged++;
				MD7::Globals::GLogger.FmtWrite(ELogLevel::Info,
				    "SFG2CAND2 rva={:#x} addr={:#x} objectsPtr={:#x} maxEl={} numEl={} maxCh={} numCh={}\n",
				    Rva, Addr, ObjectsPtr, MaxElements, NumElements, MaxChunks, NumChunks);
			}
		}

		MD7::Globals::GLogger.FmtWrite(ELogLevel::Info,
		    "SFG2CAND2 scan complete ({} candidates checked, {} plausible)\n",
		    sizeof(Candidates) / sizeof(Candidates[0]), logged);

		// Return 0 on purpose: we're only here to dump diagnostics this run.
		return 0;
	}
};
