#pragma once

namespace OpenALWrapper {

	public ref class ALFW
	{
	public:
		static void Init();
		static bool InitOpenAL();
		static void Shutdown();
	};
}
