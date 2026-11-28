using System.Collections;

public class LinkedList : IEnumerable<int>
{
    private Node? _head;
    private Node? _tail;

    /// <summary>
    /// Insert a new node at the front (i.e. the head) of the linked list.
    /// </summary>
    public void InsertHead(int value)
    {
        // Create new node
        Node newNode = new(value);
        // If the list is empty, then point both head and tail to the new node.
        if (_head is null)
        {
            _head = newNode;
            _tail = newNode;
        }
        // If the list is not empty, then only head will be affected.
        else
        {
            newNode.Next = _head; // Connect new node to the previous head
            _head.Prev = newNode; // Connect the previous head to the new node
            _head = newNode; // Update the head to point to the new node
        }
    }

    /// <summary>
    /// Insert a new node at the back (i.e. the tail) of the linked list.
    /// </summary>
    public void InsertTail(int value)
    {
        Node newNode = new(value); // Create a new item with the given value
        // If the list is empty, this item will be both the first and the last.
        if (_tail is null)
        {
            _head = newNode; // Make it the first item
            _tail = newNode; // Make it the last item too
        }
        // Otherwise, add the new item after the current last item.
        else
        {
            newNode.Prev = _tail; // Let the new item know which item comes before it
            _tail.Next = newNode; // Let the old last item know which item comes next
            _tail = newNode; // Make the new item the last one in the list
        }
    }


    /// <summary>
    /// Remove the first node (i.e. the head) of the linked list.
    /// </summary>
    public void RemoveHead()
    {
        // If the list has only one item in it, then set head and tail 
        // to null resulting in an empty list.  This condition will also
        // cover an empty list.  Its okay to set to null again.
        if (_head == _tail)
        {
            _head = null;
            _tail = null;
        }
        // If the list has more than one item in it, then only the head
        // will be affected.
        else if (_head is not null)
        {
            _head.Next!.Prev = null; // Disconnect the second node from the first node
            _head = _head.Next; // Update the head to point to the second node
        }
    }


    /// <summary>
    /// Remove the last node (i.e. the tail) of the linked list.
    /// </summary>
    public void RemoveTail()
    {
        // If the list is empty or has only one item, leave it empty.
        if (_head == _tail)
        {
            _head = null; // There is no first item anymore
            _tail = null; // There is no last item anymore
        }
        // If there is more than one item, remove only the last one.
        else if (_tail is not null)
        {
            _tail.Prev!.Next = null; // The item before the last one will have nothing after it
            _tail = _tail.Prev; // Make that item the new last item
        }
    }

    /// <summary>
    /// Insert 'newValue' after the first occurrence of 'value' in the linked list.
    /// </summary>
    public void InsertAfter(int value, int newValue)
    {
        // Search for the node that matches 'value' by starting at the 
        // head of the list.
        Node? curr = _head;
        while (curr is not null)
        {
            if (curr.Data == value)
            {
                // If the location of 'value' is at the end of the list,
                // then we can call insert_tail to add 'new_value'
                if (curr == _tail)
                {
                    InsertTail(newValue);
                }
                // For any other location of 'value', need to create a 
                // new node and reconnect the links to insert.
                else
                {
                    Node newNode = new(newValue);
                    newNode.Prev = curr; // Connect new node to the node containing 'value'
                    newNode.Next = curr.Next; // Connect new node to the node after 'value'
                    curr.Next!.Prev = newNode; // Connect node after 'value' to the new node
                    curr.Next = newNode; // Connect the node containing 'value' to the new node
                }

                return; // We can exit the function after we insert
            }

            curr = curr.Next; // Go to the next node to search for 'value'
        }
    }

    /// <summary>
    /// Remove the first node that contains 'value'.
    /// </summary>
    public void Remove(int value)
    {
        Node? curr = _head; // Start looking at the first item
        // Keep looking while there are still items to check.
        while (curr is not null)
        {
            // Check whether this item has the value we want to remove.
            if (curr.Data == value)
            {
                // If it is the first item, use the method that removes the first item.
                if (curr == _head)
                {
                    RemoveHead(); // Remove the first item and update the start of the list
                }
                // If it is the last item, use the method that removes the last item.
                else if (curr == _tail)
                {
                    RemoveTail(); // Remove the last item and update the end of the list
                }
                // If it is in the middle, connect the items on either side of it.
                else
                {
                    curr.Prev!.Next = curr.Next; // The item before it now skips to the item after it
                    curr.Next!.Prev = curr.Prev; // The item after it now goes back to the item before it
                }

                return; // Stop here so only the first match is removed
            }

            curr = curr.Next; // Move to the next item and keep looking
        }
    }

    /// <summary>
    /// Search for all instances of 'oldValue' and replace the value to 'newValue'.
    /// </summary>
    public void Replace(int oldValue, int newValue)
    {
        Node? curr = _head; // Start with the first item
        // Check every item until we reach the end of the list.
        while (curr is not null)
        {
            // See whether this item has the value we want to change.
            if (curr.Data == oldValue)
            {
                curr.Data = newValue; // Give this item the new value
            }

            curr = curr.Next; // Move to the next item so we can change all matches
        }
    }

    /// <summary>
    /// Yields all values in the linked list
    /// </summary>
    IEnumerator IEnumerable.GetEnumerator()
    {
        // call the generic version of the method
        return this.GetEnumerator();
    }

    /// <summary>
    /// Iterate forward through the Linked List
    /// </summary>
    public IEnumerator<int> GetEnumerator()
    {
        var curr = _head; // Start at the beginning since this is a forward iteration.
        while (curr is not null)
        {
            yield return curr.Data; // Provide (yield) each item to the user
            curr = curr.Next; // Go forward in the linked list
        }
    }

    /// <summary>
    /// Iterate backward through the Linked List
    /// </summary>
    public IEnumerable Reverse()
    {
        var curr = _tail; // Start with the last item
        // Keep going backward while there is still an item to read.
        while (curr is not null)
        {
            yield return curr.Data; // Give foreach this item's value, one at a time
            curr = curr.Prev; // Move to the item before this one
        }
    }

    public override string ToString()
    {
        return "<LinkedList>{" + string.Join(", ", this) + "}";
    }

    // Just for testing.
    public Boolean HeadAndTailAreNull()
    {
        return _head is null && _tail is null;
    }

    // Just for testing.
    public Boolean HeadAndTailAreNotNull()
    {
        return _head is not null && _tail is not null;
    }
}

public static class IntArrayExtensionMethods {
    public static string AsString(this IEnumerable array) {
        return "<IEnumerable>{" + string.Join(", ", array.Cast<int>()) + "}";
    }
}