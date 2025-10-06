using AutoMapper;
using SoundBoard.BussinessObject.Dto.MusicCycles;
using SoundBoard.BussinessObject.Dto.MusicCycleTransition;
using SoundBoard.BussinessObject.Dto.MusicLibrary;
using SoundBoard.BussinessObject.Dto.Palylist;
using SoundBoard.BussinessObject.Dto.PlaylistItem;
using SoundBoard.BussinessObject.Dto.SessionGame;
using SoundBoard.BussinessObject.Dto.SoundEffectLibrary;
using SoundBoard.Dto.MusicCycles;
using SoundBoard.Dto.MusicFile;
using SoundBoard.Dto.MusicItem;
using SoundBoard.Dto.Palylist;
using SoundBoard.Dto.SoundFile;
using SoundBoard.Dto.Tag;
using SoundBoard.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SoundBoard.Extension_Methodes
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            // the music items
            MapperGeneric<
                MusicCycleItem,
                GetMusicCycleItemDto,
                AddMusicCyclesItemDto,
                UpdateMusicCycleItemDto
            >();

            // the music cycles
            MapperGeneric<
                MusicCycles,
                GetMusicCycleDto,
                AddMusicCyclesDto,
                UpdateMusicCyclesDto
            >();

            // the transition 

            // ========== SoundEffect Mappings ==========
            MapperGeneric<SoundEffect, GetSoundEffectDto, AddSoundEffectDto, UpdateSoundEffectDto>();

            // Mapping personnalisé pour les tags
            CreateMap<SoundEffect, GetSoundEffectDto>()
                .ForMember(dest => dest.Tags,
                    opt => opt.MapFrom(src => src.SoundEffectTags != null
                        ? src.SoundEffectTags.Select(st => st.Tag.Name).ToList()
                        : null));

            // ========== SoundEffectLibrary Mappings ==========
            MapperGeneric<SoundEffectLibrary, GetSoundEffectLibraryDto, AddSoundEffectLibraryDto, UpdateSoundEffectLibraryDto>();
            CreateMap<SoundEffectLibrary, GetSoundEffectLibrarySummaryDto>()
                .ForMember(dest => dest.SoundEffectsCount,
                    opt => opt.MapFrom(src => src.SoundEffects != null ? src.SoundEffects.Count : 0));

            // ========== Music Mappings ==========
            MapperGeneric<Music, GetMusicFileDto, AddMusicFileDto, UpdateMusicFileDto>();

            // Mapping personnalisé pour les tags
            CreateMap<Music, GetMusicFileDto>()
                .ForMember(dest => dest.Tags,
                    opt => opt.MapFrom(src => src.MusicTags != null
                        ? src.MusicTags.Select(mt => mt.UserTag.Name).ToList()
                        : null));

            // ========== MusicLibrairies Mappings ==========
            MapperGeneric<MusicLibrairies, GetMusicLibrariesDto, AddMusicLibrariesDto, UpdateMusicLibrariesDto>();
            CreateMap<MusicLibrairies, GetMusicLibrariesSummaryDto>()
                .ForMember(dest => dest.MusicsCount,
                    opt => opt.MapFrom(src => src.Musics != null ? src.Musics.Count : 0));

            // ========== Playlist Mappings ==========
            MapperGeneric<Playlist, GetPlaylistDto, AddPlaylistDto, UpdatePlaylistDto>();
            CreateMap<Playlist, GetPlaylistSummaryDto>()
                .ForMember(dest => dest.ItemsCount,
                    opt => opt.MapFrom(src => src.Items != null ? src.Items.Count : 0));

            // ========== PlaylistItem Mappings ==========
            MapperGeneric<PlaylistItem, GetPlaylistItemDto, AddPlaylistItemDto, UpdatePlaylistItemDto>();

            // Mapping personnalisé pour inclure les noms
            CreateMap<PlaylistItem, GetPlaylistItemDto>()
                .ForMember(dest => dest.MusicName,
                    opt => opt.MapFrom(src => src.Music != null ? src.Music.Title : null))
                .ForMember(dest => dest.SoundEffectName,
                    opt => opt.MapFrom(src => src.SoundEffect != null ? src.SoundEffect.Name : null));

            // ========== MusicCycles Mappings ==========
            MapperGeneric<MusicCycles, GetMusicCycleDto, AddMusicCyclesDto, UpdateMusicCyclesDto>();
            CreateMap<MusicCycles, GetMusicCycleSummaryDto>()
                .ForMember(dest => dest.ItemsCount,
                    opt => opt.MapFrom(src => src.Items != null ? src.Items.Count : 0));

            // Mapping personnalisé pour les transitions
            CreateMap<MusicCycles, GetMusicCycleDto>()
                .ForMember(dest => dest.TransitionsFrom,
                    opt => opt.MapFrom(src => src.TransitionFrom))
                .ForMember(dest => dest.TransitionsTo,
                    opt => opt.MapFrom(src => src.TransitionTo));

            // ========== MusicCycleItem Mappings ==========
            MapperGeneric<MusicCycleItem, GetMusicCycleItemDto, AddMusicCyclesItemDto, UpdateMusicCycleItemDto>();

            // Mapping personnalisé pour inclure le titre de la musique
            CreateMap<MusicCycleItem, GetMusicCycleItemDto>()
                .ForMember(dest => dest.MusicTitle,
                    opt => opt.MapFrom(src => src.Music != null ? src.Music.Title : null));

            // ========== MusicCycleTransition Mappings ==========
            MapperGeneric<MusicCycleTransition, GetMusicCycleTransitionDto, AddMusicCycleTransitionDto, UpdateMusicCycleTransitionDto>();

            // Mapping personnalisé pour inclure les noms des cycles
            CreateMap<MusicCycleTransition, GetMusicCycleTransitionDto>()
                .ForMember(dest => dest.NextCyclesName,
                    opt => opt.MapFrom(src => src.NextCycles != null ? src.NextCycles.Name : null))
                .ForMember(dest => dest.PreviousCyclesName,
                    opt => opt.MapFrom(src => src.PreviousCycles != null ? src.PreviousCycles.Name : null));

            // ========== SessionGame Mappings ==========
            MapperGeneric<SessionGame, GetSessionGameDto, AddSessionGameDto, UpdateSessionGameDto>();
            CreateMap<SessionGame, GetSessionSummuryDto>()
                .ForMember(dest => dest.CyclesCount,
                    opt => opt.MapFrom(src => src.Cycles != null ? src.Cycles.Count : 0));

            // ========== UserTag Mappings ==========
            CreateMap<UserTag, GetUserTagDto>();
            CreateMap<AddUserTagDto, UserTag>();
            CreateMap<UpdateUserTagDto, UserTag>();
        }

        public void MapperGeneric<TEntity, TGetDto, TAddDto, TUpdateDto>()
            where TEntity : class
            where TGetDto : class
            where TAddDto : class
            where TUpdateDto : class
        {
            CreateMap<TEntity, TGetDto>();
            CreateMap<TUpdateDto, TEntity>();
            CreateMap<TAddDto, TEntity>();
        }
    }
}
