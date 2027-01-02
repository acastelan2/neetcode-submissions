class MyHashSet {
private:
    vector<bool> bucket;
public:
    MyHashSet(): bucket(1000001) 
    {      
    }
    
    void add(int key) {
        bucket[key] = true;
    }
    
    void remove(int key) {
        bucket[key] = false;
    }
    
    bool contains(int key) {
        return bucket[key];
    }
};

/**
 * Your MyHashSet object will be instantiated and called as such:
 * MyHashSet* obj = new MyHashSet();
 * obj->add(key);
 * obj->remove(key);
 * bool param_3 = obj->contains(key);
 */