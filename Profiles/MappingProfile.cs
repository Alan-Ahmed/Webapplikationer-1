using APIinlamning1.Models;
using AutoMapper;

namespace APIinlamning1.Profiles;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // User
        CreateMap<User, UserDto>();
        CreateMap<CreateUserDto, User>();
        CreateMap<UpdateUserDto, User>();

        // Post
        CreateMap<Post, PostDto>();
        CreateMap<CreatePostDto, Post>();
        CreateMap<UpdatePostDto, Post>();

        // Comment
        CreateMap<Comment, CommentDto>();
        CreateMap<CreateCommentDto, Comment>();
    }
}
