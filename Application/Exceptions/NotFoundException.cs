namespace Application.Exceptions
{
    public class NotFoundException : Exception
    {
        public NotFoundException(string message) : base(message) { }

        public NotFoundException(string entitet, object id)
            : base($"{entitet} sa id {id} ne postoji.") { }
    }
}
