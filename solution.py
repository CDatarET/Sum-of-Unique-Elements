class Solution:
    def sumOfUnique(self, nums):
        d = {}
        for n in nums:
            if n in d:
                d[n] = 0
            else:
                d[n] = n
    
        return sum(d.values())
