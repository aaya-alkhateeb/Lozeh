
using Lozeh.Domain.Entities;

namespace Lozeh.Domain.Interfaces
{
    public interface IPostRepository
    {

        //initial methods for CRUD operations on PostEntity; will be edited later as needed

        #region getPostByIdSummary
        /// <summary>
        /// Retrieves a PostEntity by its ID from the database. Throws a KeyNotFoundException if the post is not found.
        /// </summary>
        /// <param name="id"></param>
        /// <returns>a PostEntity instance</returns>
        /// <exception cref="KeyNotFoundException">when the post with the specified ID is not found</exception>
        #endregion
        Task<PostEntity> GetPostByIdAsync(long id);

        #region getAllPostsSummary
        /// <summary>
        /// Retrieves all PostEntity objects from the database.
        /// </summary>
        /// <returns>A collection of PostEntity instances.</returns>
        #endregion
        Task<IEnumerable<PostEntity>> GetAllPostsAsync();

        #region addSummary
        /// <summary>
        /// Adds a new PostEntity to the database.
        /// </summary>
        /// <param name="post"></param>
        #endregion
        Task<PostEntity> AddPostAsync(PostEntity post);
        
        #region updateSummary
        /// <summary>
        /// Updates an existing PostEntity in the database.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="post"></param>
        /// <exception cref="KeyNotFoundException">when the post with the specified ID is not found</exception>
        #endregion
        Task<PostEntity> UpdatePostAsync(PostEntity post);

        #region deleteSummary
        /// <summary>
        /// Deletes a PostEntity from the database.
        /// </summary>
        /// <param name="id"></param>
        /// <exception cref="KeyNotFoundException">when the post with the specified ID is not found</exception>
        #endregion
        Task DeletePostAsync(long id);
    }
}