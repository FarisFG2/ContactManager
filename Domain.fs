namespace Team3.ContactManager

/// A single contact. Records give us immutable, named fields for free.
type Contact = {
    Id: int
    Name: string
    Phone: string
    Email: string
}

/// The whole address book is an immutable Map keyed by contact Id.
type ContactBook = Map<int, Contact>

module ContactBook =
    /// The empty book every session starts from.
    let empty = Map.empty
