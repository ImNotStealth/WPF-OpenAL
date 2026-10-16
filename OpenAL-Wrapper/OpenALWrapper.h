#pragma once

namespace OpenALWrapper {

	public ref class ALFW
	{
	public:
		static void Init();
		static bool InitOpenAL();
		static void Shutdown();

		static void GenBuffers(array<unsigned int>^ buffers);
		static void GenSources(array<unsigned int>^ sources);
		static bool LoadWaveToBuffer(System::String^ path, unsigned int buffer);
		static bool LoadOggToBuffer(System::String^ path, unsigned int buffer);

		static void Sourcei(unsigned int sid, int param, int value);
		static void Sourcef(unsigned int sid, int param, float value);
		static void SourcePlay(unsigned int sid);
		static void SourcePause(unsigned int sid);
		static void SourceStop(unsigned int sid);

		static int GetSourcei(unsigned int sid, int param);

		static float GetOffsetSeconds(unsigned int sid);
		static float GetLength(unsigned int bid);

	public:
		static const int AL_LOOPING = 0x1007;
		static const int AL_BUFFER = 0x1009;
		static const int AL_GAIN = 0x100A;
		static const int AL_SEC_OFFSET = 0x1024;
		static const int AL_SOURCE_STATE = 0x1010;
		static const int AL_INITIAL = 0x1011;
		static const int AL_PLAYING = 0x1012;
		static const int AL_PAUSED = 0x1013;
		static const int AL_STOPPED = 0x1014;
	};
}
