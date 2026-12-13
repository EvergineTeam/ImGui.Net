using Evergine.Mathematics;
using Evergine.Bindings.Imgui;
using System;
using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Evergine.Bindings.Imgui
{
	public unsafe partial struct ImColor
	{
		public Vector4 Value;

		public ImColor HSV(float h, float s, float v, float a = 1.0f)
		{
			return ImguiNative.ImColor_HSV(h, s, v, a);
		}

		public void SetHSV(float h, float s, float v, float a = 1.0f)
		{
			ImguiNative.ImColor_SetHSV(self, h, s, v, a);
		}

		public ImColor* self => (ImColor*)Unsafe.AsPointer(ref this);

	}

	public unsafe partial struct ImDrawChannel
	{
		public ImVector _CmdBuffer;
		public ImVector _IdxBuffer;
	}

	public unsafe partial struct ImDrawCmd
	{
		public Vector4 ClipRect;
		public ImTextureRef TexRef;
		public uint VtxOffset;
		public uint IdxOffset;
		public uint ElemCount;
		public IntPtr UserCallback;
		public void* UserCallbackData;
		public int UserCallbackDataSize;
		public int UserCallbackDataOffset;

		public ulong GetTexID()
		{
			return ImguiNative.ImDrawCmd_GetTexID(self);
		}

		public ImDrawCmd* self => (ImDrawCmd*)Unsafe.AsPointer(ref this);

	}

	public unsafe partial struct ImDrawCmdHeader
	{
		public Vector4 ClipRect;
		public ImTextureRef TexRef;
		public uint VtxOffset;
	}

	public unsafe partial struct ImDrawData
	{
		public byte Valid;
		public int FrameCount;
		public int TotalIdxCount;
		public int TotalVtxCount;
		public ImVector CmdLists;
		public Vector2 DisplayPos;
		public Vector2 DisplaySize;
		public Vector2 FramebufferScale;
		public ImGuiViewport* OwnerViewport;
		public ImVector* Textures;

		public void AddDrawList(ImDrawList* draw_list)
		{
			ImguiNative.ImDrawData_AddDrawList(self, draw_list);
		}

		public void Clear()
		{
			ImguiNative.ImDrawData_Clear(self);
		}

		public void DeIndexAllBuffers()
		{
			ImguiNative.ImDrawData_DeIndexAllBuffers(self);
		}

		public void ScaleClipRects(Vector2 fb_scale)
		{
			ImguiNative.ImDrawData_ScaleClipRects(self, fb_scale);
		}

		public ImDrawData* self => (ImDrawData*)Unsafe.AsPointer(ref this);

	}

	public unsafe partial struct ImDrawList
	{
		public ImVector CmdBuffer;
		public ImVector IdxBuffer;
		public ImVector VtxBuffer;
		public ImDrawFlags Flags;
		public uint _VtxCurrentIdx;
		public IntPtr _Data;
		public ImDrawVert* _VtxWritePtr;
		public ushort* _IdxWritePtr;
		public ImVector _Path;
		public ImDrawCmdHeader _CmdHeader;
		public ImDrawListSplitter _Splitter;
		public ImVector _ClipRectStack;
		public ImVector _TextureStack;
		public ImVector _CallbacksDataBuf;
		public ImSmallStack__ImDrawFlags__3 _DrawFlagsStack;
		public float _FringeScale;
		public float _InvFringeScale;
		public byte _FringeScaleIsInteger;
		public byte* _OwnerName;

		public void AddBezierCubic(Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, uint col, float thickness, int num_segments = 0, ImDrawFlags flags = 0)
		{
			ImguiNative.ImDrawList_AddBezierCubic(self, p1, p2, p3, p4, col, thickness, num_segments, flags);
		}

		public void AddBezierQuadratic(Vector2 p1, Vector2 p2, Vector2 p3, uint col, float thickness, int num_segments = 0, ImDrawFlags flags = 0)
		{
			ImguiNative.ImDrawList_AddBezierQuadratic(self, p1, p2, p3, col, thickness, num_segments, flags);
		}

		public void AddCallback(IntPtr callback, void* userdata = null, uint userdata_size = 0)
		{
			ImguiNative.ImDrawList_AddCallback(self, callback, userdata, userdata_size);
		}

		public void AddCircle(Vector2 center, float radius, uint col, int num_segments = 0, float thickness = 1.0f, ImDrawFlags flags = 0)
		{
			ImguiNative.ImDrawList_AddCircle(self, center, radius, col, num_segments, thickness, flags);
		}

		public void AddCircleFilled(Vector2 center, float radius, uint col, int num_segments = 0)
		{
			ImguiNative.ImDrawList_AddCircleFilled(self, center, radius, col, num_segments);
		}

		public void AddConcavePolyFilled(Vector2* points, int num_points, uint col)
		{
			ImguiNative.ImDrawList_AddConcavePolyFilled(self, points, num_points, col);
		}

		public void AddConvexPolyFilled(Vector2* points, int num_points, uint col, ImDrawFlags flags = 0)
		{
			ImguiNative.ImDrawList_AddConvexPolyFilled(self, points, num_points, col, flags);
		}

		public void AddDrawCmd()
		{
			ImguiNative.ImDrawList_AddDrawCmd(self);
		}

		public void AddEllipse(Vector2 center, Vector2 radius, uint col, float rot = 0.0f, int num_segments = 0, float thickness = 1.0f, ImDrawFlags flags = 0)
		{
			ImguiNative.ImDrawList_AddEllipse(self, center, radius, col, rot, num_segments, thickness, flags);
		}

		public void AddEllipseFilled(Vector2 center, Vector2 radius, uint col, float rot = 0.0f, int num_segments = 0)
		{
			ImguiNative.ImDrawList_AddEllipseFilled(self, center, radius, col, rot, num_segments);
		}

		public void AddImage(ImTextureRef tex_ref, Vector2 p_min, Vector2 p_max, Vector2 uv_min, Vector2 uv_max, uint col = 4294967295)
		{
			ImguiNative.ImDrawList_AddImage(self, tex_ref, p_min, p_max, uv_min, uv_max, col);
		}

		public void AddImageQuad(ImTextureRef tex_ref, Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, Vector2 uv1, Vector2 uv2, Vector2 uv3, Vector2 uv4, uint col = 4294967295)
		{
			ImguiNative.ImDrawList_AddImageQuad(self, tex_ref, p1, p2, p3, p4, uv1, uv2, uv3, uv4, col);
		}

		public void AddImageRounded(ImTextureRef tex_ref, Vector2 p_min, Vector2 p_max, Vector2 uv_min, Vector2 uv_max, uint col, float rounding, ImDrawFlags flags = 0)
		{
			ImguiNative.ImDrawList_AddImageRounded(self, tex_ref, p_min, p_max, uv_min, uv_max, col, rounding, flags);
		}

		public void AddLine(Vector2 p1, Vector2 p2, uint col, float thickness = 1.0f, ImDrawFlags flags = 0)
		{
			ImguiNative.ImDrawList_AddLine(self, p1, p2, col, thickness, flags);
		}

		public void AddLineH(float min_x, float max_x, float y, uint col, float thickness = 1.0f, ImDrawFlags flags = 0)
		{
			ImguiNative.ImDrawList_AddLineH(self, min_x, max_x, y, col, thickness, flags);
		}

		public void AddLineV(float x, float min_y, float max_y, uint col, float thickness = 1.0f, ImDrawFlags flags = 0)
		{
			ImguiNative.ImDrawList_AddLineV(self, x, min_y, max_y, col, thickness, flags);
		}

		public void AddNgon(Vector2 center, float radius, uint col, int num_segments, float thickness = 1.0f, ImDrawFlags flags = 0)
		{
			ImguiNative.ImDrawList_AddNgon(self, center, radius, col, num_segments, thickness, flags);
		}

		public void AddNgonFilled(Vector2 center, float radius, uint col, int num_segments)
		{
			ImguiNative.ImDrawList_AddNgonFilled(self, center, radius, col, num_segments);
		}

		public void AddPolyline(Vector2* points, int num_points, uint col, float thickness, ImDrawFlags flags = 0)
		{
			ImguiNative.ImDrawList_AddPolyline(self, points, num_points, col, thickness, flags);
		}

		public void AddQuad(Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, uint col, float thickness = 1.0f, ImDrawFlags flags = 0)
		{
			ImguiNative.ImDrawList_AddQuad(self, p1, p2, p3, p4, col, thickness, flags);
		}

		public void AddQuadFilled(Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, uint col)
		{
			ImguiNative.ImDrawList_AddQuadFilled(self, p1, p2, p3, p4, col);
		}

		public void AddRect(Vector2 p_min, Vector2 p_max, uint col, float rounding = 0.0f, float thickness = 1.0f, ImDrawFlags flags = 0)
		{
			ImguiNative.ImDrawList_AddRect(self, p_min, p_max, col, rounding, thickness, flags);
		}

		public void AddRectFilled(Vector2 p_min, Vector2 p_max, uint col, float rounding = 0.0f, ImDrawFlags flags = 0)
		{
			ImguiNative.ImDrawList_AddRectFilled(self, p_min, p_max, col, rounding, flags);
		}

		public void AddRectFilledMultiColor(Vector2 p_min, Vector2 p_max, uint col_upr_left, uint col_upr_right, uint col_bot_right, uint col_bot_left)
		{
			ImguiNative.ImDrawList_AddRectFilledMultiColor(self, p_min, p_max, col_upr_left, col_upr_right, col_bot_right, col_bot_left);
		}

		public void AddText_Vec2(Vector2 pos, uint col, [MarshalAs(UnmanagedType.LPUTF8Str)] string text_begin, [MarshalAs(UnmanagedType.LPUTF8Str)] string text_end = null)
		{
			ImguiNative.ImDrawList_AddText_Vec2(self, pos, col, text_begin, text_end);
		}

		public void AddText_FontPtr(ImFont* font, float font_size, Vector2 pos, uint col, [MarshalAs(UnmanagedType.LPUTF8Str)] string text_begin, [MarshalAs(UnmanagedType.LPUTF8Str)] string text_end = null, float wrap_width = 0.0f, Vector4* cpu_fine_clip_rect = null)
		{
			ImguiNative.ImDrawList_AddText_FontPtr(self, font, font_size, pos, col, text_begin, text_end, wrap_width, cpu_fine_clip_rect);
		}

		public void AddTriangle(Vector2 p1, Vector2 p2, Vector2 p3, uint col, float thickness = 1.0f, ImDrawFlags flags = 0)
		{
			ImguiNative.ImDrawList_AddTriangle(self, p1, p2, p3, col, thickness, flags);
		}

		public void AddTriangleFilled(Vector2 p1, Vector2 p2, Vector2 p3, uint col)
		{
			ImguiNative.ImDrawList_AddTriangleFilled(self, p1, p2, p3, col);
		}

		public void ChannelsMerge()
		{
			ImguiNative.ImDrawList_ChannelsMerge(self);
		}

		public void ChannelsSetCurrent(int n)
		{
			ImguiNative.ImDrawList_ChannelsSetCurrent(self, n);
		}

		public void ChannelsSplit(int count)
		{
			ImguiNative.ImDrawList_ChannelsSplit(self, count);
		}

		public ImDrawList* CloneOutput()
		{
			return ImguiNative.ImDrawList_CloneOutput(self);
		}

		public Vector2 GetClipRectMax()
		{
			return ImguiNative.ImDrawList_GetClipRectMax(self);
		}

		public Vector2 GetClipRectMin()
		{
			return ImguiNative.ImDrawList_GetClipRectMin(self);
		}

		public void PathArcTo(Vector2 center, float radius, float a_min, float a_max, int num_segments = 0)
		{
			ImguiNative.ImDrawList_PathArcTo(self, center, radius, a_min, a_max, num_segments);
		}

		public void PathArcToFast(Vector2 center, float radius, int a_min_of_12, int a_max_of_12)
		{
			ImguiNative.ImDrawList_PathArcToFast(self, center, radius, a_min_of_12, a_max_of_12);
		}

		public void PathBezierCubicCurveTo(Vector2 p2, Vector2 p3, Vector2 p4, int num_segments = 0)
		{
			ImguiNative.ImDrawList_PathBezierCubicCurveTo(self, p2, p3, p4, num_segments);
		}

		public void PathBezierQuadraticCurveTo(Vector2 p2, Vector2 p3, int num_segments = 0)
		{
			ImguiNative.ImDrawList_PathBezierQuadraticCurveTo(self, p2, p3, num_segments);
		}

		public void PathClear()
		{
			ImguiNative.ImDrawList_PathClear(self);
		}

		public void PathEllipticalArcTo(Vector2 center, Vector2 radius, float rot, float a_min, float a_max, int num_segments = 0)
		{
			ImguiNative.ImDrawList_PathEllipticalArcTo(self, center, radius, rot, a_min, a_max, num_segments);
		}

		public void PathFillConcave(uint col)
		{
			ImguiNative.ImDrawList_PathFillConcave(self, col);
		}

		public void PathFillConvex(uint col, ImDrawFlags flags = 0)
		{
			ImguiNative.ImDrawList_PathFillConvex(self, col, flags);
		}

		public void PathLineTo(Vector2 pos)
		{
			ImguiNative.ImDrawList_PathLineTo(self, pos);
		}

		public void PathLineToMergeDuplicate(Vector2 pos)
		{
			ImguiNative.ImDrawList_PathLineToMergeDuplicate(self, pos);
		}

		public void PathRect(Vector2 rect_min, Vector2 rect_max, float rounding = 0.0f, ImDrawFlags flags = 0)
		{
			ImguiNative.ImDrawList_PathRect(self, rect_min, rect_max, rounding, flags);
		}

		public void PathStroke(uint col, float thickness = 1.0f, ImDrawFlags flags = 0)
		{
			ImguiNative.ImDrawList_PathStroke(self, col, thickness, flags);
		}

		public void PopClipRect()
		{
			ImguiNative.ImDrawList_PopClipRect(self);
		}

		public void PopDrawFlag()
		{
			ImguiNative.ImDrawList_PopDrawFlag(self);
		}

		public void PopTexture()
		{
			ImguiNative.ImDrawList_PopTexture(self);
		}

		public void PrimQuadUV(Vector2 a, Vector2 b, Vector2 c, Vector2 d, Vector2 uv_a, Vector2 uv_b, Vector2 uv_c, Vector2 uv_d, uint col)
		{
			ImguiNative.ImDrawList_PrimQuadUV(self, a, b, c, d, uv_a, uv_b, uv_c, uv_d, col);
		}

		public void PrimRect(Vector2 a, Vector2 b, uint col)
		{
			ImguiNative.ImDrawList_PrimRect(self, a, b, col);
		}

		public void PrimRectUV(Vector2 a, Vector2 b, Vector2 uv_a, Vector2 uv_b, uint col)
		{
			ImguiNative.ImDrawList_PrimRectUV(self, a, b, uv_a, uv_b, col);
		}

		public void PrimReserve(int idx_count, int vtx_count)
		{
			ImguiNative.ImDrawList_PrimReserve(self, idx_count, vtx_count);
		}

		public void PrimUnreserve(int idx_count, int vtx_count)
		{
			ImguiNative.ImDrawList_PrimUnreserve(self, idx_count, vtx_count);
		}

		public void PrimVtx(Vector2 pos, Vector2 uv, uint col)
		{
			ImguiNative.ImDrawList_PrimVtx(self, pos, uv, col);
		}

		public void PrimWriteIdx(ushort idx)
		{
			ImguiNative.ImDrawList_PrimWriteIdx(self, idx);
		}

		public void PrimWriteVtx(Vector2 pos, Vector2 uv, uint col)
		{
			ImguiNative.ImDrawList_PrimWriteVtx(self, pos, uv, col);
		}

		public void PushClipRect(Vector2 clip_rect_min, Vector2 clip_rect_max, [MarshalAs(UnmanagedType.I1)] bool intersect_with_current_clip_rect = true)
		{
			ImguiNative.ImDrawList_PushClipRect(self, clip_rect_min, clip_rect_max, intersect_with_current_clip_rect);
		}

		public void PushClipRectFullScreen()
		{
			ImguiNative.ImDrawList_PushClipRectFullScreen(self);
		}

		public void PushDrawFlag(ImDrawFlags flags, [MarshalAs(UnmanagedType.I1)] bool enabled)
		{
			ImguiNative.ImDrawList_PushDrawFlag(self, flags, enabled);
		}

		public void PushTexture(ImTextureRef tex_ref)
		{
			ImguiNative.ImDrawList_PushTexture(self, tex_ref);
		}

		public void _AddLine(Vector2 p1, Vector2 p2, uint col, float thickness, ImDrawFlags flags)
		{
			ImguiNative.ImDrawList__AddLine(self, p1, p2, col, thickness, flags);
		}

		public void _AddPolyline(Vector2* points, int num_points, uint col, float thickness, ImDrawFlags flags, float max_inner_offset)
		{
			ImguiNative.ImDrawList__AddPolyline(self, points, num_points, col, thickness, flags, max_inner_offset);
		}

		public void _AddRectBaked(Vector2 p_min, Vector2 p_max, uint col, float r, float t, Vector4 tex_uvs, ImDrawFlags flags)
		{
			ImguiNative.ImDrawList__AddRectBaked(self, p_min, p_max, col, r, t, tex_uvs, flags);
		}

		public void _AddRectFilledBaked(Vector2 p_min, Vector2 p_max, uint col, float r, Vector4 tex_uvs, ImDrawFlags flags)
		{
			ImguiNative.ImDrawList__AddRectFilledBaked(self, p_min, p_max, col, r, tex_uvs, flags);
		}

		public void _AddRectTinyRounding(Vector2 p_min, Vector2 p_max, uint col, float rounding, float thickness, ImDrawFlags flags)
		{
			ImguiNative.ImDrawList__AddRectTinyRounding(self, p_min, p_max, col, rounding, thickness, flags);
		}

		public int _CalcCircleAutoSegmentCount(float radius)
		{
			return ImguiNative.ImDrawList__CalcCircleAutoSegmentCount(self, radius);
		}

		public float _CalculateCenterBiasedOffset(float thickness)
		{
			return ImguiNative.ImDrawList__CalculateCenterBiasedOffset(self, thickness);
		}

		public void _ClearFreeMemory()
		{
			ImguiNative.ImDrawList__ClearFreeMemory(self);
		}

		public void _OnChangedClipRect()
		{
			ImguiNative.ImDrawList__OnChangedClipRect(self);
		}

		public void _OnChangedTexture()
		{
			ImguiNative.ImDrawList__OnChangedTexture(self);
		}

		public void _OnChangedVtxOffset()
		{
			ImguiNative.ImDrawList__OnChangedVtxOffset(self);
		}

		public void _PathArcToFastEx(Vector2 center, float radius, int a_min_sample, int a_max_sample, int a_step)
		{
			ImguiNative.ImDrawList__PathArcToFastEx(self, center, radius, a_min_sample, a_max_sample, a_step);
		}

		public void _PathArcToN(Vector2 center, float radius, float a_min, float a_max, int num_segments)
		{
			ImguiNative.ImDrawList__PathArcToN(self, center, radius, a_min, a_max, num_segments);
		}

		public void _PopUnusedDrawCmd()
		{
			ImguiNative.ImDrawList__PopUnusedDrawCmd(self);
		}

		public void _ResetForNewFrame()
		{
			ImguiNative.ImDrawList__ResetForNewFrame(self);
		}

		public void _SelectLineTexture(float screen_thickness, Vector2* out_uv0, Vector2* out_uv1, float* out_fringe, ImDrawFlags flags)
		{
			ImguiNative.ImDrawList__SelectLineTexture(self, screen_thickness, out_uv0, out_uv1, out_fringe, flags);
		}

		public void _SetDrawListSharedData(IntPtr data)
		{
			ImguiNative.ImDrawList__SetDrawListSharedData(self, data);
		}

		public void _SetPixelDensity(float pixel_density)
		{
			ImguiNative.ImDrawList__SetPixelDensity(self, pixel_density);
		}

		public void _SetTexture(ImTextureRef tex_ref)
		{
			ImguiNative.ImDrawList__SetTexture(self, tex_ref);
		}

		public void _TryMergeDrawCmds()
		{
			ImguiNative.ImDrawList__TryMergeDrawCmds(self);
		}

		public ImDrawList* self => (ImDrawList*)Unsafe.AsPointer(ref this);

	}

	public unsafe partial struct ImDrawListSplitter
	{
		public int _Current;
		public int _Count;
		public ImVector _Channels;

		public void Clear()
		{
			ImguiNative.ImDrawListSplitter_Clear(self);
		}

		public void ClearFreeMemory()
		{
			ImguiNative.ImDrawListSplitter_ClearFreeMemory(self);
		}

		public void Merge(ImDrawList* draw_list)
		{
			ImguiNative.ImDrawListSplitter_Merge(self, draw_list);
		}

		public void SetCurrentChannel(ImDrawList* draw_list, int channel_idx)
		{
			ImguiNative.ImDrawListSplitter_SetCurrentChannel(self, draw_list, channel_idx);
		}

		public void Split(ImDrawList* draw_list, int count)
		{
			ImguiNative.ImDrawListSplitter_Split(self, draw_list, count);
		}

		public ImDrawListSplitter* self => (ImDrawListSplitter*)Unsafe.AsPointer(ref this);

	}

	public unsafe partial struct ImDrawVert
	{
		public Vector2 pos;
		public Vector2 uv;
		public uint col;
	}

	public unsafe partial struct ImFont
	{
		public ImFontBaked* LastBaked;
		public ImFontAtlas* OwnerAtlas;
		public ImFontFlags Flags;
		public float CurrentRasterizerDensity;
		public uint FontId;
		public float LegacySize;
		public ImVector Sources;
		public ushort EllipsisChar;
		public ushort FallbackChar;
		public fixed byte Used8kPagesMap[1];
		public byte EllipsisAutoBake;
		public ImGuiStorage RemapPairs;

		public void AddRemapCodepoint(ushort from_codepoint, ushort to_codepoint)
		{
			ImguiNative.ImFont_AddRemapCodepoint(self, from_codepoint, to_codepoint);
		}

		public void AddRemapCodepointToGlyphIndex(ushort from_codepoint, int font_src_idx, int glyph_idx)
		{
			ImguiNative.ImFont_AddRemapCodepointToGlyphIndex(self, from_codepoint, font_src_idx, glyph_idx);
		}

		public Vector2 CalcTextSizeA(float size, float max_width, float wrap_width, [MarshalAs(UnmanagedType.LPUTF8Str)] string text_begin, [MarshalAs(UnmanagedType.LPUTF8Str)] string text_end = null, char** out_remaining = null)
		{
			return ImguiNative.ImFont_CalcTextSizeA(self, size, max_width, wrap_width, text_begin, text_end, out_remaining);
		}

		public string CalcWordWrapPosition(float size, [MarshalAs(UnmanagedType.LPUTF8Str)] string text, [MarshalAs(UnmanagedType.LPUTF8Str)] string text_end, float wrap_width)
		{
			return ImguiNative.ImFont_CalcWordWrapPosition(self, size, text, text_end, wrap_width);
		}

		public void ClearOutputData()
		{
			ImguiNative.ImFont_ClearOutputData(self);
		}

		public string GetDebugName()
		{
			return ImguiNative.ImFont_GetDebugName(self);
		}

		public ImFontBaked* GetFontBaked(float font_size, float density = -1.0f)
		{
			return ImguiNative.ImFont_GetFontBaked(self, font_size, density);
		}

		public bool IsGlyphInFont(ushort c)
		{
			return ImguiNative.ImFont_IsGlyphInFont(self, c);
		}

		public bool IsGlyphRangeUnused(uint c_begin, uint c_last)
		{
			return ImguiNative.ImFont_IsGlyphRangeUnused(self, c_begin, c_last);
		}

		public bool IsLoaded()
		{
			return ImguiNative.ImFont_IsLoaded(self);
		}

		public void RenderChar(ImDrawList* draw_list, float size, Vector2 pos, uint col, ushort c, Vector4* cpu_fine_clip = null)
		{
			ImguiNative.ImFont_RenderChar(self, draw_list, size, pos, col, c, cpu_fine_clip);
		}

		public void RenderText(ImDrawList* draw_list, float size, Vector2 pos, uint col, Vector4 clip_rect, [MarshalAs(UnmanagedType.LPUTF8Str)] string text_begin, [MarshalAs(UnmanagedType.LPUTF8Str)] string text_end, float wrap_width = 0.0f, ImDrawTextFlags flags = 0)
		{
			ImguiNative.ImFont_RenderText(self, draw_list, size, pos, col, clip_rect, text_begin, text_end, wrap_width, flags);
		}

		public ImFont* self => (ImFont*)Unsafe.AsPointer(ref this);

	}

	public unsafe partial struct ImFontAtlas
	{
		public ImFontAtlasFlags Flags;
		public ImTextureFormat TexDesiredFormat;
		public int TexGlyphPadding;
		public int TexMinWidth;
		public int TexMinHeight;
		public int TexMaxWidth;
		public int TexMaxHeight;
		public void* UserData;
		public ImTextureRef TexRef;
		public ImTextureData* TexData;
		public ImVector TexList;
		public byte Locked;
		public byte RendererHasTextures;
		public byte TexIsBuilt;
		public byte TexPixelsUseColors;
		public Vector2 TexUvScale;
		public Vector2 TexUvWhitePixel;
		public ImVector Fonts;
		public ImVector Sources;
		public int TexNextUniqueID;
		public int FontNextUniqueID;
		public ImVector DrawListSharedDatas;
		public IntPtr Builder;
		public IntPtr FontLoader;
		public byte* FontLoaderName;
		public void* FontLoaderData;
		public uint FontLoaderFlags;
		public int RefCount;
		public IntPtr OwnerContext;

		public int AddCustomRect(int width, int height, ImFontAtlasRect* out_r = null)
		{
			return ImguiNative.ImFontAtlas_AddCustomRect(self, width, height, out_r);
		}

		public ImFont* AddFont(ImFontConfig* font_cfg)
		{
			return ImguiNative.ImFontAtlas_AddFont(self, font_cfg);
		}

		public ImFont* AddFontDefault(ImFontConfig* font_cfg = null)
		{
			return ImguiNative.ImFontAtlas_AddFontDefault(self, font_cfg);
		}

		public ImFont* AddFontDefaultBitmap(ImFontConfig* font_cfg = null)
		{
			return ImguiNative.ImFontAtlas_AddFontDefaultBitmap(self, font_cfg);
		}

		public ImFont* AddFontDefaultVector(ImFontConfig* font_cfg = null)
		{
			return ImguiNative.ImFontAtlas_AddFontDefaultVector(self, font_cfg);
		}

		public ImFont* AddFontFromFileTTF([MarshalAs(UnmanagedType.LPUTF8Str)] string filename, float size_pixels = 0.0f, ImFontConfig* font_cfg = null, ushort* glyph_ranges = null)
		{
			return ImguiNative.ImFontAtlas_AddFontFromFileTTF(self, filename, size_pixels, font_cfg, glyph_ranges);
		}

		public ImFont* AddFontFromMemoryCompressedBase85TTF([MarshalAs(UnmanagedType.LPUTF8Str)] string compressed_font_data_base85, float size_pixels = 0.0f, ImFontConfig* font_cfg = null, ushort* glyph_ranges = null)
		{
			return ImguiNative.ImFontAtlas_AddFontFromMemoryCompressedBase85TTF(self, compressed_font_data_base85, size_pixels, font_cfg, glyph_ranges);
		}

		public ImFont* AddFontFromMemoryCompressedTTF(void* compressed_font_data, int compressed_font_data_size, float size_pixels = 0.0f, ImFontConfig* font_cfg = null, ushort* glyph_ranges = null)
		{
			return ImguiNative.ImFontAtlas_AddFontFromMemoryCompressedTTF(self, compressed_font_data, compressed_font_data_size, size_pixels, font_cfg, glyph_ranges);
		}

		public ImFont* AddFontFromMemoryTTF(void* font_data, int font_data_size, float size_pixels = 0.0f, ImFontConfig* font_cfg = null, ushort* glyph_ranges = null)
		{
			return ImguiNative.ImFontAtlas_AddFontFromMemoryTTF(self, font_data, font_data_size, size_pixels, font_cfg, glyph_ranges);
		}

		public void Clear()
		{
			ImguiNative.ImFontAtlas_Clear(self);
		}

		public void ClearFonts()
		{
			ImguiNative.ImFontAtlas_ClearFonts(self);
		}

		public void ClearInputData()
		{
			ImguiNative.ImFontAtlas_ClearInputData(self);
		}

		public void ClearTexData()
		{
			ImguiNative.ImFontAtlas_ClearTexData(self);
		}

		public void CompactCache()
		{
			ImguiNative.ImFontAtlas_CompactCache(self);
		}

		public bool GetCustomRect(int id, ImFontAtlasRect* out_r)
		{
			return ImguiNative.ImFontAtlas_GetCustomRect(self, id, out_r);
		}

		public ushort* GetGlyphRangesDefault()
		{
			return ImguiNative.ImFontAtlas_GetGlyphRangesDefault(self);
		}

		public void RemoveCustomRect(int id)
		{
			ImguiNative.ImFontAtlas_RemoveCustomRect(self, id);
		}

		public void RemoveFont(ImFont* font)
		{
			ImguiNative.ImFontAtlas_RemoveFont(self, font);
		}

		public void SetFontLoader(IntPtr font_loader)
		{
			ImguiNative.ImFontAtlas_SetFontLoader(self, font_loader);
		}

		public ImFontAtlas* self => (ImFontAtlas*)Unsafe.AsPointer(ref this);

	}

	public unsafe partial struct ImFontAtlasRect
	{
		public ushort x;
		public ushort y;
		public ushort w;
		public ushort h;
		public Vector2 uv0;
		public Vector2 uv1;
	}

	public unsafe partial struct ImFontBaked
	{
		public ImVector IndexAdvanceX;
		public float FallbackAdvanceX;
		public float Size;
		public float RasterizerDensity;
		public ImVector IndexLookup;
		public ImVector Glyphs;
		public int FallbackGlyphIndex;
		public float Ascent;
		public float Descent;
		public uint MetricsTotalSurface;
		public uint WantDestroy;
		public uint LoadNoFallback;
		public uint LoadNoRenderOnLayout;
		public int LastUsedFrame;
		public uint BakedId;
		public ImFont* OwnerFont;
		public void* FontLoaderDatas;

		public void ClearOutputData()
		{
			ImguiNative.ImFontBaked_ClearOutputData(self);
		}

		public ImFontGlyph* FindGlyph(ushort c)
		{
			return ImguiNative.ImFontBaked_FindGlyph(self, c);
		}

		public ImFontGlyph* FindGlyphNoFallback(ushort c)
		{
			return ImguiNative.ImFontBaked_FindGlyphNoFallback(self, c);
		}

		public float GetCharAdvance(ushort c)
		{
			return ImguiNative.ImFontBaked_GetCharAdvance(self, c);
		}

		public bool IsGlyphLoaded(ushort c)
		{
			return ImguiNative.ImFontBaked_IsGlyphLoaded(self, c);
		}

		public ImFontBaked* self => (ImFontBaked*)Unsafe.AsPointer(ref this);

	}

	public unsafe partial struct ImFontConfig
	{
		public fixed byte Name[40];
		public void* FontData;
		public int FontDataSize;
		public byte FontDataOwnedByAtlas;
		public byte MergeMode;
		public byte PixelSnapH;
		public sbyte OversampleH;
		public sbyte OversampleV;
		public ushort EllipsisChar;
		public float SizePixels;
		public ushort* GlyphRanges;
		public ushort* GlyphExcludeRanges;
		public Vector2 GlyphOffset;
		public float GlyphMinAdvanceX;
		public float GlyphMaxAdvanceX;
		public float GlyphExtraAdvanceX;
		public uint FontNo;
		public uint FontLoaderFlags;
		public float RasterizerMultiply;
		public float RasterizerDensity;
		public float ExtraSizeScale;
		public ImFontFlags Flags;
		public ImFont* DstFont;
		public IntPtr FontLoader;
		public void* FontLoaderData;
	}

	public unsafe partial struct ImFontGlyph
	{
		public uint Colored;
		public uint Visible;
		public uint SourceIdx;
		public uint Codepoint;
		public float AdvanceX;
		public float X0;
		public float Y0;
		public float X1;
		public float Y1;
		public float U0;
		public float V0;
		public float U1;
		public float V1;
		public int PackId;
	}

	public unsafe partial struct ImFontGlyphRangesBuilder
	{
		public ImVector UsedChars;

		public void AddChar(ushort c)
		{
			ImguiNative.ImFontGlyphRangesBuilder_AddChar(self, c);
		}

		public void AddRanges(ushort* ranges)
		{
			ImguiNative.ImFontGlyphRangesBuilder_AddRanges(self, ranges);
		}

		public void AddText([MarshalAs(UnmanagedType.LPUTF8Str)] string text, [MarshalAs(UnmanagedType.LPUTF8Str)] string text_end = null)
		{
			ImguiNative.ImFontGlyphRangesBuilder_AddText(self, text, text_end);
		}

		public void BuildRanges(ImVector* out_ranges)
		{
			ImguiNative.ImFontGlyphRangesBuilder_BuildRanges(self, out_ranges);
		}

		public void Clear()
		{
			ImguiNative.ImFontGlyphRangesBuilder_Clear(self);
		}

		public bool GetBit(uint n)
		{
			return ImguiNative.ImFontGlyphRangesBuilder_GetBit(self, n);
		}

		public void SetBit(uint n)
		{
			ImguiNative.ImFontGlyphRangesBuilder_SetBit(self, n);
		}

		public ImFontGlyphRangesBuilder* self => (ImFontGlyphRangesBuilder*)Unsafe.AsPointer(ref this);

	}

	public unsafe partial struct ImGuiIO
	{
		public ImGuiConfigFlags ConfigFlags;
		public ImGuiBackendFlags BackendFlags;
		public Vector2 DisplaySize;
		public Vector2 DisplayFramebufferScale;
		public float DeltaTime;
		public float IniSavingRate;
		public byte* IniFilename;
		public byte* LogFilename;
		public void* UserData;
		public ImFontAtlas* Fonts;
		public ImFont* FontDefault;
		public byte FontAllowUserScaling;
		public byte ConfigNavSwapGamepadButtons;
		public byte ConfigNavMoveSetMousePos;
		public byte ConfigNavCaptureKeyboard;
		public byte ConfigNavEscapeClearFocusItem;
		public byte ConfigNavEscapeClearFocusWindow;
		public byte ConfigNavCursorVisibleAuto;
		public byte ConfigNavCursorVisibleAlways;
		public byte ConfigDockingNoSplit;
		public byte ConfigDockingNoDockingOver;
		public byte ConfigDockingWithShift;
		public byte ConfigDockingAlwaysTabBar;
		public byte ConfigDockingTransparentPayload;
		public byte ConfigViewportsNoAutoMerge;
		public byte ConfigViewportsNoTaskBarIcon;
		public byte ConfigViewportsNoDecoration;
		public byte ConfigViewportsNoDefaultParent;
		public byte ConfigViewportsPlatformFocusSetsImGuiFocus;
		public byte ConfigDpiScaleFonts;
		public byte ConfigDpiScaleViewports;
		public byte ConfigMacOSXBehaviors;
		public byte ConfigInputTrickleEventQueue;
		public byte ConfigInputTextCursorBlink;
		public byte ConfigInputTextEnterKeepActive;
		public ImGuiColorEditFlags ConfigColorEditFlags;
		public byte ConfigDragClickToInputText;
		public byte ConfigWindowsResizeFromEdges;
		public byte ConfigWindowsMoveFromTitleBarOnly;
		public byte ConfigWindowsCopyContentsWithCtrlC;
		public byte ConfigScrollbarScrollByPage;
		public byte ConfigIniSettingsSaveLastUsedDate;
		public int ConfigIniSettingsAutoDiscardMonths;
		public byte ConfigDebugIniSettings;
		public byte MouseDrawCursor;
		public float ConfigMemoryCompactTimer;
		public float MouseDoubleClickTime;
		public float MouseDoubleClickMaxDist;
		public float MouseSingleClickDelay;
		public float MouseDragThreshold;
		public float KeyRepeatDelay;
		public float KeyRepeatRate;
		public byte ConfigErrorRecovery;
		public byte ConfigErrorRecoveryEnableAssert;
		public byte ConfigErrorRecoveryEnableDebugLog;
		public byte ConfigErrorRecoveryEnableTooltip;
		public byte ConfigDebugIsDebuggerPresent;
		public byte ConfigDebugHighlightIdConflicts;
		public byte ConfigDebugHighlightIdConflictsShowItemPicker;
		public byte ConfigDebugBeginReturnValueOnce;
		public byte ConfigDebugBeginReturnValueLoop;
		public byte ConfigDebugIgnoreFocusLoss;
		public byte ConfigDebugDrawListDefaultsToStrokeLegacy;
		public byte* BackendPlatformName;
		public byte* BackendRendererName;
		public void* BackendPlatformUserData;
		public void* BackendRendererUserData;
		public void* BackendLanguageUserData;
		public byte WantCaptureMouse;
		public byte WantCaptureKeyboard;
		public byte WantTextInput;
		public byte WantSetMousePos;
		public byte WantSaveIniSettings;
		public byte NavActive;
		public byte NavVisible;
		public float Framerate;
		public int MetricsRenderVertices;
		public int MetricsRenderIndices;
		public int MetricsRenderWindows;
		public int MetricsActiveWindows;
		public Vector2 MouseDelta;
		public IntPtr Ctx;
		public Vector2 MousePos;
		public fixed byte MouseDown[5];
		public float MouseWheel;
		public float MouseWheelH;
		public ImGuiMouseSource MouseSource;
		public uint MouseHoveredViewport;
		public byte KeyCtrl;
		public byte KeyShift;
		public byte KeyAlt;
		public byte KeySuper;
		public ImGuiKey KeyMods;
		public ImGuiKeyData KeysData_0;
		public ImGuiKeyData KeysData_1;
		public ImGuiKeyData KeysData_2;
		public ImGuiKeyData KeysData_3;
		public ImGuiKeyData KeysData_4;
		public ImGuiKeyData KeysData_5;
		public ImGuiKeyData KeysData_6;
		public ImGuiKeyData KeysData_7;
		public ImGuiKeyData KeysData_8;
		public ImGuiKeyData KeysData_9;
		public ImGuiKeyData KeysData_10;
		public ImGuiKeyData KeysData_11;
		public ImGuiKeyData KeysData_12;
		public ImGuiKeyData KeysData_13;
		public ImGuiKeyData KeysData_14;
		public ImGuiKeyData KeysData_15;
		public ImGuiKeyData KeysData_16;
		public ImGuiKeyData KeysData_17;
		public ImGuiKeyData KeysData_18;
		public ImGuiKeyData KeysData_19;
		public ImGuiKeyData KeysData_20;
		public ImGuiKeyData KeysData_21;
		public ImGuiKeyData KeysData_22;
		public ImGuiKeyData KeysData_23;
		public ImGuiKeyData KeysData_24;
		public ImGuiKeyData KeysData_25;
		public ImGuiKeyData KeysData_26;
		public ImGuiKeyData KeysData_27;
		public ImGuiKeyData KeysData_28;
		public ImGuiKeyData KeysData_29;
		public ImGuiKeyData KeysData_30;
		public ImGuiKeyData KeysData_31;
		public ImGuiKeyData KeysData_32;
		public ImGuiKeyData KeysData_33;
		public ImGuiKeyData KeysData_34;
		public ImGuiKeyData KeysData_35;
		public ImGuiKeyData KeysData_36;
		public ImGuiKeyData KeysData_37;
		public ImGuiKeyData KeysData_38;
		public ImGuiKeyData KeysData_39;
		public ImGuiKeyData KeysData_40;
		public ImGuiKeyData KeysData_41;
		public ImGuiKeyData KeysData_42;
		public ImGuiKeyData KeysData_43;
		public ImGuiKeyData KeysData_44;
		public ImGuiKeyData KeysData_45;
		public ImGuiKeyData KeysData_46;
		public ImGuiKeyData KeysData_47;
		public ImGuiKeyData KeysData_48;
		public ImGuiKeyData KeysData_49;
		public ImGuiKeyData KeysData_50;
		public ImGuiKeyData KeysData_51;
		public ImGuiKeyData KeysData_52;
		public ImGuiKeyData KeysData_53;
		public ImGuiKeyData KeysData_54;
		public ImGuiKeyData KeysData_55;
		public ImGuiKeyData KeysData_56;
		public ImGuiKeyData KeysData_57;
		public ImGuiKeyData KeysData_58;
		public ImGuiKeyData KeysData_59;
		public ImGuiKeyData KeysData_60;
		public ImGuiKeyData KeysData_61;
		public ImGuiKeyData KeysData_62;
		public ImGuiKeyData KeysData_63;
		public ImGuiKeyData KeysData_64;
		public ImGuiKeyData KeysData_65;
		public ImGuiKeyData KeysData_66;
		public ImGuiKeyData KeysData_67;
		public ImGuiKeyData KeysData_68;
		public ImGuiKeyData KeysData_69;
		public ImGuiKeyData KeysData_70;
		public ImGuiKeyData KeysData_71;
		public ImGuiKeyData KeysData_72;
		public ImGuiKeyData KeysData_73;
		public ImGuiKeyData KeysData_74;
		public ImGuiKeyData KeysData_75;
		public ImGuiKeyData KeysData_76;
		public ImGuiKeyData KeysData_77;
		public ImGuiKeyData KeysData_78;
		public ImGuiKeyData KeysData_79;
		public ImGuiKeyData KeysData_80;
		public ImGuiKeyData KeysData_81;
		public ImGuiKeyData KeysData_82;
		public ImGuiKeyData KeysData_83;
		public ImGuiKeyData KeysData_84;
		public ImGuiKeyData KeysData_85;
		public ImGuiKeyData KeysData_86;
		public ImGuiKeyData KeysData_87;
		public ImGuiKeyData KeysData_88;
		public ImGuiKeyData KeysData_89;
		public ImGuiKeyData KeysData_90;
		public ImGuiKeyData KeysData_91;
		public ImGuiKeyData KeysData_92;
		public ImGuiKeyData KeysData_93;
		public ImGuiKeyData KeysData_94;
		public ImGuiKeyData KeysData_95;
		public ImGuiKeyData KeysData_96;
		public ImGuiKeyData KeysData_97;
		public ImGuiKeyData KeysData_98;
		public ImGuiKeyData KeysData_99;
		public ImGuiKeyData KeysData_100;
		public ImGuiKeyData KeysData_101;
		public ImGuiKeyData KeysData_102;
		public ImGuiKeyData KeysData_103;
		public ImGuiKeyData KeysData_104;
		public ImGuiKeyData KeysData_105;
		public ImGuiKeyData KeysData_106;
		public ImGuiKeyData KeysData_107;
		public ImGuiKeyData KeysData_108;
		public ImGuiKeyData KeysData_109;
		public ImGuiKeyData KeysData_110;
		public ImGuiKeyData KeysData_111;
		public ImGuiKeyData KeysData_112;
		public ImGuiKeyData KeysData_113;
		public ImGuiKeyData KeysData_114;
		public ImGuiKeyData KeysData_115;
		public ImGuiKeyData KeysData_116;
		public ImGuiKeyData KeysData_117;
		public ImGuiKeyData KeysData_118;
		public ImGuiKeyData KeysData_119;
		public ImGuiKeyData KeysData_120;
		public ImGuiKeyData KeysData_121;
		public ImGuiKeyData KeysData_122;
		public ImGuiKeyData KeysData_123;
		public ImGuiKeyData KeysData_124;
		public ImGuiKeyData KeysData_125;
		public ImGuiKeyData KeysData_126;
		public ImGuiKeyData KeysData_127;
		public ImGuiKeyData KeysData_128;
		public ImGuiKeyData KeysData_129;
		public ImGuiKeyData KeysData_130;
		public ImGuiKeyData KeysData_131;
		public ImGuiKeyData KeysData_132;
		public ImGuiKeyData KeysData_133;
		public ImGuiKeyData KeysData_134;
		public ImGuiKeyData KeysData_135;
		public ImGuiKeyData KeysData_136;
		public ImGuiKeyData KeysData_137;
		public ImGuiKeyData KeysData_138;
		public ImGuiKeyData KeysData_139;
		public ImGuiKeyData KeysData_140;
		public ImGuiKeyData KeysData_141;
		public ImGuiKeyData KeysData_142;
		public ImGuiKeyData KeysData_143;
		public ImGuiKeyData KeysData_144;
		public ImGuiKeyData KeysData_145;
		public ImGuiKeyData KeysData_146;
		public ImGuiKeyData KeysData_147;
		public ImGuiKeyData KeysData_148;
		public ImGuiKeyData KeysData_149;
		public ImGuiKeyData KeysData_150;
		public ImGuiKeyData KeysData_151;
		public ImGuiKeyData KeysData_152;
		public ImGuiKeyData KeysData_153;
		public ImGuiKeyData KeysData_154;
		public byte WantCaptureMouseUnlessPopupClose;
		public Vector2 MousePosPrev;
		public Vector2 MouseClickedPos_0;
		public Vector2 MouseClickedPos_1;
		public Vector2 MouseClickedPos_2;
		public Vector2 MouseClickedPos_3;
		public Vector2 MouseClickedPos_4;
		public fixed double MouseClickedTime[5];
		public fixed byte MouseClicked[5];
		public fixed byte MouseDoubleClicked[5];
		public fixed ushort MouseClickedCount[5];
		public fixed ushort MouseClickedLastCount[5];
		public fixed byte MouseReleased[5];
		public fixed double MouseReleasedTime[5];
		public fixed byte MouseDownOwned[5];
		public fixed byte MouseDownOwnedUnlessPopupClose[5];
		public byte MouseWheelRequestAxisSwap;
		public byte MouseCtrlLeftAsRightClick;
		public fixed float MouseDownDuration[5];
		public fixed float MouseDownDurationPrev[5];
		public Vector2 MouseDragMaxDistanceAbs_0;
		public Vector2 MouseDragMaxDistanceAbs_1;
		public Vector2 MouseDragMaxDistanceAbs_2;
		public Vector2 MouseDragMaxDistanceAbs_3;
		public Vector2 MouseDragMaxDistanceAbs_4;
		public fixed float MouseDragMaxDistanceSqr[5];
		public float PenPressure;
		public byte AppFocusLost;
		public byte AppAcceptingEvents;
		public ushort InputQueueSurrogate;
		public ImVector InputQueueCharacters;

		public void AddFocusEvent([MarshalAs(UnmanagedType.I1)] bool focused)
		{
			ImguiNative.ImGuiIO_AddFocusEvent(self, focused);
		}

		public void AddInputCharacter(uint c)
		{
			ImguiNative.ImGuiIO_AddInputCharacter(self, c);
		}

		public void AddInputCharacterUTF16(ushort c)
		{
			ImguiNative.ImGuiIO_AddInputCharacterUTF16(self, c);
		}

		public void AddInputCharactersUTF8([MarshalAs(UnmanagedType.LPUTF8Str)] string str)
		{
			ImguiNative.ImGuiIO_AddInputCharactersUTF8(self, str);
		}

		public void AddKeyAnalogEvent(ImGuiKey key, [MarshalAs(UnmanagedType.I1)] bool down, float v)
		{
			ImguiNative.ImGuiIO_AddKeyAnalogEvent(self, key, down, v);
		}

		public void AddKeyEvent(ImGuiKey key, [MarshalAs(UnmanagedType.I1)] bool down)
		{
			ImguiNative.ImGuiIO_AddKeyEvent(self, key, down);
		}

		public void AddMouseButtonEvent(int button, [MarshalAs(UnmanagedType.I1)] bool down)
		{
			ImguiNative.ImGuiIO_AddMouseButtonEvent(self, button, down);
		}

		public void AddMousePosEvent(float x, float y)
		{
			ImguiNative.ImGuiIO_AddMousePosEvent(self, x, y);
		}

		public void AddMouseSourceEvent(ImGuiMouseSource source)
		{
			ImguiNative.ImGuiIO_AddMouseSourceEvent(self, source);
		}

		public void AddMouseViewportEvent(uint id)
		{
			ImguiNative.ImGuiIO_AddMouseViewportEvent(self, id);
		}

		public void AddMouseWheelEvent(float wheel_x, float wheel_y)
		{
			ImguiNative.ImGuiIO_AddMouseWheelEvent(self, wheel_x, wheel_y);
		}

		public void ClearEventsQueue()
		{
			ImguiNative.ImGuiIO_ClearEventsQueue(self);
		}

		public void ClearInputKeys()
		{
			ImguiNative.ImGuiIO_ClearInputKeys(self);
		}

		public void ClearInputMouse()
		{
			ImguiNative.ImGuiIO_ClearInputMouse(self);
		}

		public void SetAppAcceptingEvents([MarshalAs(UnmanagedType.I1)] bool accepting_events)
		{
			ImguiNative.ImGuiIO_SetAppAcceptingEvents(self, accepting_events);
		}

		public void SetKeyEventNativeData(ImGuiKey key, int native_keycode, int native_scancode, int native_legacy_index = -1)
		{
			ImguiNative.ImGuiIO_SetKeyEventNativeData(self, key, native_keycode, native_scancode, native_legacy_index);
		}

		public ImGuiIO* self => (ImGuiIO*)Unsafe.AsPointer(ref this);

	}

	public unsafe partial struct ImGuiInputTextCallbackData
	{
		public IntPtr Ctx;
		public ImGuiInputTextFlags EventFlag;
		public ImGuiInputTextFlags Flags;
		public void* UserData;
		public uint ID;
		public ImGuiKey EventKey;
		public ushort EventChar;
		public byte EventActivated;
		public byte BufDirty;
		public byte* Buf;
		public int BufTextLen;
		public int BufSize;
		public int CursorPos;
		public int SelectionStart;
		public int SelectionEnd;

		public void ClearSelection()
		{
			ImguiNative.ImGuiInputTextCallbackData_ClearSelection(self);
		}

		public void DeleteChars(int pos, int bytes_count)
		{
			ImguiNative.ImGuiInputTextCallbackData_DeleteChars(self, pos, bytes_count);
		}

		public bool HasSelection()
		{
			return ImguiNative.ImGuiInputTextCallbackData_HasSelection(self);
		}

		public void InsertChars(int pos, [MarshalAs(UnmanagedType.LPUTF8Str)] string text, [MarshalAs(UnmanagedType.LPUTF8Str)] string text_end = null)
		{
			ImguiNative.ImGuiInputTextCallbackData_InsertChars(self, pos, text, text_end);
		}

		public void SelectAll()
		{
			ImguiNative.ImGuiInputTextCallbackData_SelectAll(self);
		}

		public void SetSelection(int s, int e)
		{
			ImguiNative.ImGuiInputTextCallbackData_SetSelection(self, s, e);
		}

		public ImGuiInputTextCallbackData* self => (ImGuiInputTextCallbackData*)Unsafe.AsPointer(ref this);

	}

	public unsafe partial struct ImGuiKeyData
	{
		public byte Down;
		public float DownDuration;
		public float DownDurationPrev;
		public float AnalogValue;
	}

	public unsafe partial struct ImGuiListClipper
	{
		public int DisplayStart;
		public int DisplayEnd;
		public int UserIndex;
		public int ItemsCount;
		public float ItemsHeight;
		public ImGuiListClipperFlags Flags;
		public double StartPosY;
		public double StartSeekOffsetY;
		public IntPtr Ctx;
		public void* TempData;

		public void Begin(int items_count, float items_height = -1.0f)
		{
			ImguiNative.ImGuiListClipper_Begin(self, items_count, items_height);
		}

		public void End()
		{
			ImguiNative.ImGuiListClipper_End(self);
		}

		public void IncludeItemByIndex(int item_index)
		{
			ImguiNative.ImGuiListClipper_IncludeItemByIndex(self, item_index);
		}

		public void IncludeItemsByIndex(int item_begin, int item_end)
		{
			ImguiNative.ImGuiListClipper_IncludeItemsByIndex(self, item_begin, item_end);
		}

		public void SeekCursorForItem(int item_index)
		{
			ImguiNative.ImGuiListClipper_SeekCursorForItem(self, item_index);
		}

		public bool Step()
		{
			return ImguiNative.ImGuiListClipper_Step(self);
		}

		public ImGuiListClipper* self => (ImGuiListClipper*)Unsafe.AsPointer(ref this);

	}

	public unsafe partial struct ImGuiMultiSelectIO
	{
		public ImVector Requests;
		public long RangeSrcItem;
		public long NavIdItem;
		public byte NavIdSelected;
		public byte RangeSrcReset;
		public int ItemsCount;
	}

	public unsafe partial struct ImGuiOnceUponAFrame
	{
		public int RefFrame;
	}

	public unsafe partial struct ImGuiPayload
	{
		public void* Data;
		public int DataSize;
		public uint SourceId;
		public uint SourceParentId;
		public int DataFrameCount;
		public fixed byte DataType[33];
		public byte Preview;
		public byte Delivery;

		public void Clear()
		{
			ImguiNative.ImGuiPayload_Clear(self);
		}

		public bool IsDataType([MarshalAs(UnmanagedType.LPUTF8Str)] string type)
		{
			return ImguiNative.ImGuiPayload_IsDataType(self, type);
		}

		public bool IsDelivery()
		{
			return ImguiNative.ImGuiPayload_IsDelivery(self);
		}

		public bool IsPreview()
		{
			return ImguiNative.ImGuiPayload_IsPreview(self);
		}

		public ImGuiPayload* self => (ImGuiPayload*)Unsafe.AsPointer(ref this);

	}

	public unsafe partial struct ImGuiPlatformIO
	{
		public IntPtr Platform_GetClipboardTextFn;
		public IntPtr Platform_SetClipboardTextFn;
		public void* Platform_ClipboardUserData;
		public IntPtr Platform_OpenInShellFn;
		public void* Platform_OpenInShellUserData;
		public IntPtr Platform_SetImeDataFn;
		public void* Platform_ImeUserData;
		public ushort Platform_LocaleDecimalPoint;
		public int Platform_SessionDate;
		public int Renderer_TextureMaxWidth;
		public int Renderer_TextureMaxHeight;
		public void* Renderer_RenderState;
		public IntPtr DrawCallback_ResetRenderState;
		public IntPtr DrawCallback_SetSamplerLinear;
		public IntPtr DrawCallback_SetSamplerNearest;
		public IntPtr DrawCallback_SetSamplerFromTex;
		public IntPtr Platform_CreateWindow;
		public IntPtr Platform_DestroyWindow;
		public IntPtr Platform_ShowWindow;
		public IntPtr Platform_SetWindowPos;
		public IntPtr Platform_GetWindowPos;
		public IntPtr Platform_SetWindowSize;
		public IntPtr Platform_GetWindowSize;
		public IntPtr Platform_GetWindowFramebufferScale;
		public IntPtr Platform_SetWindowFocus;
		public IntPtr Platform_GetWindowFocus;
		public IntPtr Platform_GetWindowMinimized;
		public IntPtr Platform_SetWindowTitle;
		public IntPtr Platform_SetWindowAlpha;
		public IntPtr Platform_UpdateWindow;
		public IntPtr Platform_RenderWindow;
		public IntPtr Platform_SwapBuffers;
		public IntPtr Platform_GetWindowDpiScale;
		public IntPtr Platform_OnChangedViewport;
		public IntPtr Platform_GetWindowWorkAreaInsets;
		public IntPtr Platform_CreateVkSurface;
		public IntPtr Renderer_CreateWindow;
		public IntPtr Renderer_DestroyWindow;
		public IntPtr Renderer_SetWindowSize;
		public IntPtr Renderer_RenderWindow;
		public IntPtr Renderer_SwapBuffers;
		public ImVector Monitors;
		public ImVector Textures;
		public ImVector Viewports;

		public void ClearPlatformHandlers()
		{
			ImguiNative.ImGuiPlatformIO_ClearPlatformHandlers(self);
		}

		public void ClearRendererHandlers()
		{
			ImguiNative.ImGuiPlatformIO_ClearRendererHandlers(self);
		}

		public ImGuiPlatformIO* self => (ImGuiPlatformIO*)Unsafe.AsPointer(ref this);

	}

	public unsafe partial struct ImGuiPlatformImeData
	{
		public byte WantVisible;
		public byte WantTextInput;
		public Vector2 InputPos;
		public float InputLineHeight;
		public uint ViewportId;
	}

	public unsafe partial struct ImGuiPlatformMonitor
	{
		public Vector2 MainPos;
		public Vector2 MainSize;
		public Vector2 WorkPos;
		public Vector2 WorkSize;
		public float DpiScale;
		public void* PlatformHandle;
	}

	public unsafe partial struct ImGuiSelectionBasicStorage
	{
		public int Size;
		public byte PreserveOrder;
		public void* UserData;
		public IntPtr AdapterIndexToStorageId;
		public int _SelectionOrder;
		public ImGuiStorage _Storage;

		public void ApplyRequests(ImGuiMultiSelectIO* ms_io)
		{
			ImguiNative.ImGuiSelectionBasicStorage_ApplyRequests(self, ms_io);
		}

		public void Clear()
		{
			ImguiNative.ImGuiSelectionBasicStorage_Clear(self);
		}

		public bool Contains(uint id)
		{
			return ImguiNative.ImGuiSelectionBasicStorage_Contains(self, id);
		}

		public bool GetNextSelectedItem(void** opaque_it, uint* out_id)
		{
			return ImguiNative.ImGuiSelectionBasicStorage_GetNextSelectedItem(self, opaque_it, out_id);
		}

		public uint GetStorageIdFromIndex(int idx)
		{
			return ImguiNative.ImGuiSelectionBasicStorage_GetStorageIdFromIndex(self, idx);
		}

		public void SetItemSelected(uint id, [MarshalAs(UnmanagedType.I1)] bool selected)
		{
			ImguiNative.ImGuiSelectionBasicStorage_SetItemSelected(self, id, selected);
		}

		public void Swap(ImGuiSelectionBasicStorage* r)
		{
			ImguiNative.ImGuiSelectionBasicStorage_Swap(self, r);
		}

		public ImGuiSelectionBasicStorage* self => (ImGuiSelectionBasicStorage*)Unsafe.AsPointer(ref this);

	}

	public unsafe partial struct ImGuiSelectionExternalStorage
	{
		public void* UserData;
		public IntPtr AdapterSetItemSelected;

		public void ApplyRequests(ImGuiMultiSelectIO* ms_io)
		{
			ImguiNative.ImGuiSelectionExternalStorage_ApplyRequests(self, ms_io);
		}

		public ImGuiSelectionExternalStorage* self => (ImGuiSelectionExternalStorage*)Unsafe.AsPointer(ref this);

	}

	public unsafe partial struct ImGuiSelectionRequest
	{
		public ImGuiSelectionRequestType Type;
		public byte Selected;
		public sbyte RangeDirection;
		public long RangeFirstItem;
		public long RangeLastItem;
	}

	public unsafe partial struct ImGuiSizeCallbackData
	{
		public void* UserData;
		public Vector2 Pos;
		public Vector2 CurrentSize;
		public Vector2 DesiredSize;
	}

	public unsafe partial struct ImGuiStorage
	{
		public ImVector Data;

		public void BuildSortByKey()
		{
			ImguiNative.ImGuiStorage_BuildSortByKey(self);
		}

		public void Clear()
		{
			ImguiNative.ImGuiStorage_Clear(self);
		}

		public bool GetBool(uint key, [MarshalAs(UnmanagedType.I1)] bool default_val = true)
		{
			return ImguiNative.ImGuiStorage_GetBool(self, key, default_val);
		}

		public byte* GetBoolRef(uint key, [MarshalAs(UnmanagedType.I1)] bool default_val = true)
		{
			return ImguiNative.ImGuiStorage_GetBoolRef(self, key, default_val);
		}

		public float GetFloat(uint key, float default_val = 0.0f)
		{
			return ImguiNative.ImGuiStorage_GetFloat(self, key, default_val);
		}

		public float* GetFloatRef(uint key, float default_val = 0.0f)
		{
			return ImguiNative.ImGuiStorage_GetFloatRef(self, key, default_val);
		}

		public int GetInt(uint key, int default_val = 0)
		{
			return ImguiNative.ImGuiStorage_GetInt(self, key, default_val);
		}

		public int* GetIntRef(uint key, int default_val = 0)
		{
			return ImguiNative.ImGuiStorage_GetIntRef(self, key, default_val);
		}

		public void* GetVoidPtr(uint key)
		{
			return ImguiNative.ImGuiStorage_GetVoidPtr(self, key);
		}

		public void** GetVoidPtrRef(uint key, void* default_val = null)
		{
			return ImguiNative.ImGuiStorage_GetVoidPtrRef(self, key, default_val);
		}

		public void SetAllInt(int val)
		{
			ImguiNative.ImGuiStorage_SetAllInt(self, val);
		}

		public void SetBool(uint key, [MarshalAs(UnmanagedType.I1)] bool val)
		{
			ImguiNative.ImGuiStorage_SetBool(self, key, val);
		}

		public void SetFloat(uint key, float val)
		{
			ImguiNative.ImGuiStorage_SetFloat(self, key, val);
		}

		public void SetInt(uint key, int val)
		{
			ImguiNative.ImGuiStorage_SetInt(self, key, val);
		}

		public void SetVoidPtr(uint key, void* val)
		{
			ImguiNative.ImGuiStorage_SetVoidPtr(self, key, val);
		}

		public ImGuiStorage* self => (ImGuiStorage*)Unsafe.AsPointer(ref this);

	}

	public unsafe partial struct ImGuiStyle
	{
		public float FontSizeBase;
		public float FontScaleMain;
		public float FontScaleDpi;
		public float Alpha;
		public float DisabledAlpha;
		public Vector2 WindowPadding;
		public float WindowRounding;
		public float WindowBorderSize;
		public float WindowBorderHoverPadding;
		public Vector2 WindowMinSize;
		public Vector2 WindowTitleAlign;
		public ImGuiDir WindowMenuButtonPosition;
		public float ChildRounding;
		public float ChildBorderSize;
		public float PopupRounding;
		public float PopupBorderSize;
		public Vector2 FramePadding;
		public float FrameRounding;
		public float FrameBorderSize;
		public Vector2 ItemSpacing;
		public Vector2 ItemInnerSpacing;
		public Vector2 CellPadding;
		public Vector2 TouchExtraPadding;
		public float IndentSpacing;
		public float ColumnsMinSpacing;
		public float ScrollbarSize;
		public float ScrollbarRounding;
		public float ScrollbarPadding;
		public float GrabMinSize;
		public float GrabRounding;
		public float LogSliderDeadzone;
		public float ImageRounding;
		public float ImageBorderSize;
		public float TabRounding;
		public float TabBorderSize;
		public float TabMinWidthBase;
		public float TabMinWidthShrink;
		public float TabCloseButtonMinWidthSelected;
		public float TabCloseButtonMinWidthUnselected;
		public float TabBarBorderSize;
		public float TabBarOverlineSize;
		public float TableAngledHeadersAngle;
		public Vector2 TableAngledHeadersTextAlign;
		public ImGuiTreeNodeFlags TreeLinesFlags;
		public float TreeLinesSize;
		public float TreeLinesRounding;
		public float MenuItemRounding;
		public float SelectableRounding;
		public float DragDropTargetRounding;
		public float DragDropTargetBorderSize;
		public float DragDropTargetPadding;
		public float ColorMarkerSize;
		public ImGuiDir ColorButtonPosition;
		public Vector2 ButtonTextAlign;
		public Vector2 SelectableTextAlign;
		public float InputTextCursorSize;
		public float SeparatorSize;
		public float SeparatorTextBorderSize;
		public Vector2 SeparatorTextAlign;
		public Vector2 SeparatorTextPadding;
		public Vector2 DisplayWindowPadding;
		public Vector2 DisplaySafeAreaPadding;
		public byte DockingNodeHasCloseButton;
		public float DockingSeparatorSize;
		public float MouseCursorScale;
		public Vector2 SymbolArrowSizeFactor;
		public float SymbolArrowThicknessFactor;
		public byte AntiAliasedLines;
		public byte AntiAliasedLineEnds;
		public byte AntiAliasedFill;
		public float CurveTessellationMaxError;
		public float CircleTessellationMaxError;
		public Vector4 Colors_0;
		public Vector4 Colors_1;
		public Vector4 Colors_2;
		public Vector4 Colors_3;
		public Vector4 Colors_4;
		public Vector4 Colors_5;
		public Vector4 Colors_6;
		public Vector4 Colors_7;
		public Vector4 Colors_8;
		public Vector4 Colors_9;
		public Vector4 Colors_10;
		public Vector4 Colors_11;
		public Vector4 Colors_12;
		public Vector4 Colors_13;
		public Vector4 Colors_14;
		public Vector4 Colors_15;
		public Vector4 Colors_16;
		public Vector4 Colors_17;
		public Vector4 Colors_18;
		public Vector4 Colors_19;
		public Vector4 Colors_20;
		public Vector4 Colors_21;
		public Vector4 Colors_22;
		public Vector4 Colors_23;
		public Vector4 Colors_24;
		public Vector4 Colors_25;
		public Vector4 Colors_26;
		public Vector4 Colors_27;
		public Vector4 Colors_28;
		public Vector4 Colors_29;
		public Vector4 Colors_30;
		public Vector4 Colors_31;
		public Vector4 Colors_32;
		public Vector4 Colors_33;
		public Vector4 Colors_34;
		public Vector4 Colors_35;
		public Vector4 Colors_36;
		public Vector4 Colors_37;
		public Vector4 Colors_38;
		public Vector4 Colors_39;
		public Vector4 Colors_40;
		public Vector4 Colors_41;
		public Vector4 Colors_42;
		public Vector4 Colors_43;
		public Vector4 Colors_44;
		public Vector4 Colors_45;
		public Vector4 Colors_46;
		public Vector4 Colors_47;
		public Vector4 Colors_48;
		public Vector4 Colors_49;
		public Vector4 Colors_50;
		public Vector4 Colors_51;
		public Vector4 Colors_52;
		public Vector4 Colors_53;
		public Vector4 Colors_54;
		public Vector4 Colors_55;
		public Vector4 Colors_56;
		public Vector4 Colors_57;
		public Vector4 Colors_58;
		public Vector4 Colors_59;
		public Vector4 Colors_60;
		public Vector4 Colors_61;
		public Vector4 Colors_62;
		public float HoverStationaryDelay;
		public float HoverDelayShort;
		public float HoverDelayNormal;
		public ImGuiHoveredFlags HoverFlagsForTooltipMouse;
		public ImGuiHoveredFlags HoverFlagsForTooltipNav;
		public float _MainScale;
		public float _NextFrameFontSizeBase;

		public void ScaleAllSizes(float scale_factor)
		{
			ImguiNative.ImGuiStyle_ScaleAllSizes(self, scale_factor);
		}

		public ImGuiStyle* self => (ImGuiStyle*)Unsafe.AsPointer(ref this);

	}

	public unsafe partial struct ImGuiTableColumnSortSpecs
	{
		public uint ColumnUserID;
		public short ColumnIndex;
		public short SortOrder;
		public ImGuiSortDirection SortDirection;
	}

	public unsafe partial struct ImGuiTableSortSpecs
	{
		public ImGuiTableColumnSortSpecs* Specs;
		public int SpecsCount;
		public byte SpecsDirty;
	}

	public unsafe partial struct ImGuiTextBuffer
	{
		public ImVector Buf;

		public void append([MarshalAs(UnmanagedType.LPUTF8Str)] string str, [MarshalAs(UnmanagedType.LPUTF8Str)] string str_end = null)
		{
			ImguiNative.ImGuiTextBuffer_append(self, str, str_end);
		}

		public void appendf([MarshalAs(UnmanagedType.LPUTF8Str)] string fmt)
		{
			ImguiNative.ImGuiTextBuffer_appendf(self, fmt);
		}

		public void appendf0([MarshalAs(UnmanagedType.LPUTF8Str)] string fmt)
		{
			ImguiNative.ImGuiTextBuffer_appendf0(self, fmt);
		}

		public string begin()
		{
			return ImguiNative.ImGuiTextBuffer_begin(self);
		}

		public string c_str()
		{
			return ImguiNative.ImGuiTextBuffer_c_str(self);
		}

		public void clear()
		{
			ImguiNative.ImGuiTextBuffer_clear(self);
		}

		public bool empty()
		{
			return ImguiNative.ImGuiTextBuffer_empty(self);
		}

		public string end()
		{
			return ImguiNative.ImGuiTextBuffer_end(self);
		}

		public void reserve(int capacity)
		{
			ImguiNative.ImGuiTextBuffer_reserve(self, capacity);
		}

		public void resize(int size)
		{
			ImguiNative.ImGuiTextBuffer_resize(self, size);
		}

		public int size()
		{
			return ImguiNative.ImGuiTextBuffer_size(self);
		}

		public ImGuiTextBuffer* self => (ImGuiTextBuffer*)Unsafe.AsPointer(ref this);

	}

	public unsafe partial struct ImGuiTextFilter
	{
		public fixed byte InputBuf[256];
		public int _CountExclude;
		public ImVector _Items;

		public void Build()
		{
			ImguiNative.ImGuiTextFilter_Build(self);
		}

		public void Clear()
		{
			ImguiNative.ImGuiTextFilter_Clear(self);
		}

		public bool Draw([MarshalAs(UnmanagedType.LPUTF8Str)] string label = "Filter")
		{
			return ImguiNative.ImGuiTextFilter_Draw(self, label);
		}

		public bool DrawWithHint([MarshalAs(UnmanagedType.LPUTF8Str)] string label = "Filter", [MarshalAs(UnmanagedType.LPUTF8Str)] string hint = "incl -excl")
		{
			return ImguiNative.ImGuiTextFilter_DrawWithHint(self, label, hint);
		}

		public bool IsActive()
		{
			return ImguiNative.ImGuiTextFilter_IsActive(self);
		}

		public bool PassFilter([MarshalAs(UnmanagedType.LPUTF8Str)] string text, [MarshalAs(UnmanagedType.LPUTF8Str)] string text_end = null)
		{
			return ImguiNative.ImGuiTextFilter_PassFilter(self, text, text_end);
		}

		public ImGuiTextFilter* self => (ImGuiTextFilter*)Unsafe.AsPointer(ref this);

	}

	public unsafe partial struct ImGuiViewport
	{
		public uint ID;
		public ImGuiViewportFlags Flags;
		public Vector2 Pos;
		public Vector2 Size;
		public Vector2 FramebufferScale;
		public Vector2 WorkPos;
		public Vector2 WorkSize;
		public float DpiScale;
		public uint ParentViewportId;
		public ImGuiViewport* ParentViewport;
		public ImDrawData* DrawData;
		public void* RendererUserData;
		public void* PlatformUserData;
		public void* PlatformIconData;
		public void* PlatformHandle;
		public void* PlatformHandleRaw;
		public byte PlatformWindowCreated;
		public byte PlatformRequestMove;
		public byte PlatformRequestResize;
		public byte PlatformRequestClose;

		public Vector2 GetCenter()
		{
			return ImguiNative.ImGuiViewport_GetCenter(self);
		}

		public string GetDebugName()
		{
			return ImguiNative.ImGuiViewport_GetDebugName(self);
		}

		public Vector2 GetWorkCenter()
		{
			return ImguiNative.ImGuiViewport_GetWorkCenter(self);
		}

		public ImGuiViewport* self => (ImGuiViewport*)Unsafe.AsPointer(ref this);

	}

	public unsafe partial struct ImGuiWindowClass
	{
		public uint ClassId;
		public uint ParentViewportId;
		public uint FocusRouteParentWindowId;
		public ImGuiViewportFlags ViewportFlagsOverrideSet;
		public ImGuiViewportFlags ViewportFlagsOverrideClear;
		public ImGuiTabItemFlags TabItemFlagsOverrideSet;
		public ImGuiDockNodeFlags DockNodeFlagsOverrideSet;
		public byte DockingAlwaysTabBar;
		public byte DockingAllowUnclassed;
		public void* PlatformIconData;
	}

	public unsafe partial struct ImTextureData
	{
		public int UniqueID;
		public ImTextureStatus Status;
		public void* BackendUserData;
		public void* QueueUserData;
		public ulong TexID;
		public ImTextureFormat Format;
		public int Width;
		public int Height;
		public int BytesPerPixel;
		public byte* Pixels;
		public ImTextureRect UsedRect;
		public ImTextureRect UpdateRect;
		public ImVector Updates;
		public int UnusedFrames;
		public ushort RefCount;
		public byte UseColors;
		public byte WantDestroyNextFrame;

		public void Create(ImTextureFormat format, int w, int h)
		{
			ImguiNative.ImTextureData_Create(self, format, w, h);
		}

		public void DestroyPixels()
		{
			ImguiNative.ImTextureData_DestroyPixels(self);
		}

		public int GetPitch()
		{
			return ImguiNative.ImTextureData_GetPitch(self);
		}

		public void* GetPixels()
		{
			return ImguiNative.ImTextureData_GetPixels(self);
		}

		public void* GetPixelsAt(int x, int y)
		{
			return ImguiNative.ImTextureData_GetPixelsAt(self, x, y);
		}

		public int GetSizeInBytes()
		{
			return ImguiNative.ImTextureData_GetSizeInBytes(self);
		}

		public ulong GetTexID()
		{
			return ImguiNative.ImTextureData_GetTexID(self);
		}

		public ImTextureRef GetTexRef()
		{
			return ImguiNative.ImTextureData_GetTexRef(self);
		}

		public void SetStatus(ImTextureStatus status)
		{
			ImguiNative.ImTextureData_SetStatus(self, status);
		}

		public void SetTexID(ulong tex_id)
		{
			ImguiNative.ImTextureData_SetTexID(self, tex_id);
		}

		public ImTextureData* self => (ImTextureData*)Unsafe.AsPointer(ref this);

	}

	public unsafe partial struct ImTextureRect
	{
		public ushort x;
		public ushort y;
		public ushort w;
		public ushort h;
	}

	public unsafe partial struct ImTextureRef
	{
		public ImTextureData* _TexData;
		public ulong _TexID;

		public ulong GetTexID()
		{
			return ImguiNative.ImTextureRef_GetTexID(self);
		}

		public ImTextureRef* self => (ImTextureRef*)Unsafe.AsPointer(ref this);

	}

	public unsafe partial struct ImVec2
	{
		public float x;
		public float y;
	}

	public unsafe partial struct ImVec4
	{
		public float x;
		public float y;
		public float z;
		public float w;
	}

	public unsafe partial struct STB_TexteditState
	{
		public int cursor;
		public int select_start;
		public int select_end;
		public byte insert_mode;
		public int row_count_per_page;
		public byte cursor_at_end_of_line;
		public byte initialized;
		public byte has_preferred_x;
		public byte single_line;
		public byte padding1;
		public byte padding2;
		public byte padding3;
		public float preferred_x;
		public StbUndoState undostate;
	}

	public unsafe partial struct StbTexteditRow
	{
		public float x0;
		public float x1;
		public float baseline_y_delta;
		public float ymin;
		public float ymax;
		public int num_chars;
	}

	public unsafe partial struct StbUndoRecord
	{
		public int where;
		public int insert_length;
		public int delete_length;
		public int char_storage;
	}

	public unsafe partial struct StbUndoState
	{
		public StbUndoRecord undo_rec_0;
		public StbUndoRecord undo_rec_1;
		public StbUndoRecord undo_rec_2;
		public StbUndoRecord undo_rec_3;
		public StbUndoRecord undo_rec_4;
		public StbUndoRecord undo_rec_5;
		public StbUndoRecord undo_rec_6;
		public StbUndoRecord undo_rec_7;
		public StbUndoRecord undo_rec_8;
		public StbUndoRecord undo_rec_9;
		public StbUndoRecord undo_rec_10;
		public StbUndoRecord undo_rec_11;
		public StbUndoRecord undo_rec_12;
		public StbUndoRecord undo_rec_13;
		public StbUndoRecord undo_rec_14;
		public StbUndoRecord undo_rec_15;
		public StbUndoRecord undo_rec_16;
		public StbUndoRecord undo_rec_17;
		public StbUndoRecord undo_rec_18;
		public StbUndoRecord undo_rec_19;
		public StbUndoRecord undo_rec_20;
		public StbUndoRecord undo_rec_21;
		public StbUndoRecord undo_rec_22;
		public StbUndoRecord undo_rec_23;
		public StbUndoRecord undo_rec_24;
		public StbUndoRecord undo_rec_25;
		public StbUndoRecord undo_rec_26;
		public StbUndoRecord undo_rec_27;
		public StbUndoRecord undo_rec_28;
		public StbUndoRecord undo_rec_29;
		public StbUndoRecord undo_rec_30;
		public StbUndoRecord undo_rec_31;
		public StbUndoRecord undo_rec_32;
		public StbUndoRecord undo_rec_33;
		public StbUndoRecord undo_rec_34;
		public StbUndoRecord undo_rec_35;
		public StbUndoRecord undo_rec_36;
		public StbUndoRecord undo_rec_37;
		public StbUndoRecord undo_rec_38;
		public StbUndoRecord undo_rec_39;
		public StbUndoRecord undo_rec_40;
		public StbUndoRecord undo_rec_41;
		public StbUndoRecord undo_rec_42;
		public StbUndoRecord undo_rec_43;
		public StbUndoRecord undo_rec_44;
		public StbUndoRecord undo_rec_45;
		public StbUndoRecord undo_rec_46;
		public StbUndoRecord undo_rec_47;
		public StbUndoRecord undo_rec_48;
		public StbUndoRecord undo_rec_49;
		public StbUndoRecord undo_rec_50;
		public StbUndoRecord undo_rec_51;
		public StbUndoRecord undo_rec_52;
		public StbUndoRecord undo_rec_53;
		public StbUndoRecord undo_rec_54;
		public StbUndoRecord undo_rec_55;
		public StbUndoRecord undo_rec_56;
		public StbUndoRecord undo_rec_57;
		public StbUndoRecord undo_rec_58;
		public StbUndoRecord undo_rec_59;
		public StbUndoRecord undo_rec_60;
		public StbUndoRecord undo_rec_61;
		public StbUndoRecord undo_rec_62;
		public StbUndoRecord undo_rec_63;
		public StbUndoRecord undo_rec_64;
		public StbUndoRecord undo_rec_65;
		public StbUndoRecord undo_rec_66;
		public StbUndoRecord undo_rec_67;
		public StbUndoRecord undo_rec_68;
		public StbUndoRecord undo_rec_69;
		public StbUndoRecord undo_rec_70;
		public StbUndoRecord undo_rec_71;
		public StbUndoRecord undo_rec_72;
		public StbUndoRecord undo_rec_73;
		public StbUndoRecord undo_rec_74;
		public StbUndoRecord undo_rec_75;
		public StbUndoRecord undo_rec_76;
		public StbUndoRecord undo_rec_77;
		public StbUndoRecord undo_rec_78;
		public StbUndoRecord undo_rec_79;
		public StbUndoRecord undo_rec_80;
		public StbUndoRecord undo_rec_81;
		public StbUndoRecord undo_rec_82;
		public StbUndoRecord undo_rec_83;
		public StbUndoRecord undo_rec_84;
		public StbUndoRecord undo_rec_85;
		public StbUndoRecord undo_rec_86;
		public StbUndoRecord undo_rec_87;
		public StbUndoRecord undo_rec_88;
		public StbUndoRecord undo_rec_89;
		public StbUndoRecord undo_rec_90;
		public StbUndoRecord undo_rec_91;
		public StbUndoRecord undo_rec_92;
		public StbUndoRecord undo_rec_93;
		public StbUndoRecord undo_rec_94;
		public StbUndoRecord undo_rec_95;
		public StbUndoRecord undo_rec_96;
		public StbUndoRecord undo_rec_97;
		public StbUndoRecord undo_rec_98;
		public fixed byte undo_char[999];
		public short undo_point;
		public short redo_point;
		public int undo_char_point;
		public int redo_char_point;
	}

}

